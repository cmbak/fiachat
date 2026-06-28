## Context

The current `ingester.py` directly uses Beanie models (`Job.find()`, `PdfInfo.get()`, `job.save()`) mixed with business logic (retry backoff, status transitions, polling orchestration). This couples data access to business logic, making it hard to:
- Test business logic without a real MongoDB connection
- Reuse data access patterns across multiple services
- Add new repositories without duplicating CRUD boilerplate

The ingester is the first consumer, but as the system grows (scraper, query service, admin tools), we'll need to access Job and PdfInfo from multiple places. A repository layer prevents duplication.

## Goals / Non-Goals

**Goals:**
- Separate data access (repositories) from business logic (services)
- Enable repositories to be reused by future components (scraper, query service, etc.)
- Make business logic testable without real MongoDB
- Provide a clear pattern for adding new repositories

**Non-Goals:**
- Add an ORM layer above Beanie (repositories still use Beanie directly)
- Implement advanced patterns like UnitOfWork or query builders (CRUD only)
- Change external behavior or CLI interface
- Refactor other parts of the codebase outside `python/ingester/`

## Decisions

### 1. Dependency Injection for database connection

**Decision:** Repositories receive the initialized `db` object in `__init__`, passed from `main()`.

```python
job_repo = JobRepository(db)
service = IngestionService(job_repo, pdf_repo)
```

**Rationale:**
- Explicit — no hidden dependencies or global state
- Testable — easy to inject a mock `db` or test database
- Flexible — different repositories can use different connections if needed in future

**Alternatives considered:**
- Singleton ConnectionManager: less boilerplate but harder to test and couples to global state
- Context/dependency container: adds abstraction layer, overkill for current scope

### 2. BaseRepository with generic CRUD

**Decision:** `BaseRepository` provides `get(id)`, `find(filters)`, `update(id, data)`, `create(data)`. Subclasses (`JobRepository`, `PdfInfoRepository`) only set the `model` class variable.

```python
class BaseRepository:
    async def get(self, id): return await self.model.get(id)
    async def find(self, filters): return await self.model.find(filters).to_list()
    async def update(self, id, data):
        doc = await self.model.get(id)
        for k, v in data.items(): setattr(doc, k, v)
        await doc.save()
        return doc
```

**Rationale:**
- DRY — avoids duplicating CRUD in every repository
- Extensible — new repositories (e.g., `QueryHistoryRepository`) inherit for free
- Simple — bare bones, no over-engineering

**Alternatives considered:**
- Generic repository with type hints: more Pythonic but requires metaclasses, added complexity
- Each repo implements CRUD independently: more explicit but violates DRY

### 3. Repositories accept raw Beanie query filters

**Decision:** Repositories' `find()` method accepts a dict of Beanie-compatible filters. Service builds the query.

```python
filters = {"status": "pending", "retry_after": {"$lte": datetime.utcnow()}}
jobs = await job_repo.find(filters)
```

**Rationale:**
- No abstraction layer — repositories are thin
- Flexible — service can build any Beanie query without repository special cases
- Explicit — the query logic lives in the service where business logic belongs

**Alternatives considered:**
- Named query methods (e.g., `find_pending_eligible()`): more intent-revealing but less reusable
- Query builder: adds abstraction, more boilerplate

### 4. IngestionService owns all business logic

**Decision:** `IngestionService` orchestrates polling, retry logic, status transitions, and error handling. Repositories are called only by service, never by `Ingester`.

```python
class IngestionService:
    async def poll_and_process(self):
        jobs = await self.job_repo.find({...})
        for job in jobs:
            await self.job_repo.update(job.id, {"status": "processing"})
            # ... business logic ...
```

**Rationale:**
- Clear separation — service is the authority on business rules
- Testable — mock repos, test business logic without PDF processing or MongoDB
- Reusable — if scraper or admin tools need the same retry logic, they use `IngestionService`

**Alternatives considered:**
- Repositories with named queries: conflicts with goal of thin, reusable repos
- Logic in `Ingester`: mixes concerns, harder to test

### 5. Ingester remains focused on PDF processing

**Decision:** `Ingester` retains `_get_pdf_chunks_from_url()`, `_generate_embeddings()`, `_store_chunks()`. Service calls into `Ingester` when needed, but doesn't own it.

**Rationale:**
- Single responsibility — `Ingester` is a specialized processor
- Reusable — if other workflows need PDF chunking/embedding, they use `Ingester`
- Maintains current abstraction — `Ingester` is well-designed for its job

## Risks / Trade-offs

| Risk | Mitigation |
|------|-----------|
| **Boilerplate in `main()`** — need to instantiate repos and wire dependencies | Minimal (3-4 lines); acceptable tradeoff for testability |
| **BaseRepository becomes god object** — if we over-engineer it later | Keep it bare bones; add methods only when 2+ repos need them |
| **Query logic lives in service** — service becomes query-heavy over time | Document expectations in service docstrings; consider named query methods if complexity grows |
| **Async complexity** — all repo methods are async, adds ceremony in tests | Use `pytest-asyncio` and `AsyncMock`; pattern is clear |

## Testing Strategy

**Service tests (no MongoDB required):**
- Mock repositories using `pytest-mock` / `AsyncMock`
- Test IngestionService business logic: retry backoff, status transitions, error isolation
- Test that queries are built correctly (filters passed to repositories)
- Test that repositories are called with correct parameters

**Repository tests (optional, minimal):**
- Can be tested against real Beanie if needed, or with mocks
- Verify CRUD methods map correctly to Beanie model methods
- Verify BaseRepository behavior (get, find, update, create)

**Integration tests (with real MongoDB):**
- End-to-end verification that service + repositories work with real database
- Can be run in CI/CD against a test MongoDB instance

All existing tests will be updated to use mocked repositories, eliminating the need for MongoDB in unit tests.

## Migration Plan

1. Create repository module with `BaseRepository`, `JobRepository`, `PdfInfoRepository`
2. Create service module with `IngestionService`
3. Update `main()` to instantiate and wire dependencies
4. Refactor `Ingester` to remove poll and retry logic (moved to service)
5. Create comprehensive unit tests for repositories and service using mocks
6. Update existing tests to use mock repositories
7. Ensure all tests pass without real MongoDB connection
8. Run end-to-end with real MongoDB to verify behavior is identical
9. No rollback needed — this is a refactor, not a breaking change to external interface

## Open Questions

- Should `Ingester._store_chunks()` accept a repository to insert vectors, or keep using raw `db` access? (Defer unless vectors need querying)
- Should there be a `VectorRepository` for managing the vector collection? (Defer — currently only writes, no reads)
