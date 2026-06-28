## Why

The Python ingester currently mixes data access (Beanie queries, MongoDB operations) with business logic (retry handling, job orchestration, status transitions). This coupling makes code harder to test (requires real MongoDB), harder to reuse (logic tangled with data access), and harder to extend (adding new data sources requires changes everywhere). The repository-service pattern separates these concerns: repositories handle data access, services handle business logic. This enables repositories to be reused across the codebase, business logic to be tested without MongoDB using mocked repositories, and the system to remain testable and maintainable as it grows.

## What Changes

- Create a `BaseRepository` class with generic CRUD operations (`get`, `find`, `update`, `create`)
- Create `JobRepository` and `PdfInfoRepository` that extend `BaseRepository`, each receiving the MongoDB `db` connection via dependency injection
- Create `IngestionService` that encapsulates all business logic (polling, retry backoff, status transitions) and receives repositories as dependencies
- Refactor `Ingester` to remain focused on PDF processing (downloading, chunking, embedding); `IngestionService` orchestrates its use
- Update `main()` to wire dependencies: instantiate repositories, pass them to service, then execute
- Maintain identical external behavior and command-line interface

## Capabilities

### New Capabilities
- `job-repository`: Data access layer for Job documents (CRUD operations, filtering via Beanie queries)
- `pdf-info-repository`: Data access layer for PdfInfo documents (CRUD operations, filtering via Beanie queries)
- `ingestion-service`: Business logic orchestrator (polling, retry backoff, status transitions, failure handling)
- `repository-service-testability`: Comprehensive unit tests for repositories and service using mocks (no MongoDB required)

### Modified Capabilities

## Impact

- **Code**: `python/ingester/ingester.py` refactored; new `python/ingester/repositories/` module with `base.py`, `job_repository.py`, `pdf_info_repository.py`; new `python/ingester/services/` module with `ingestion_service.py`
- **APIs**: No external API changes; internal method signatures and dependencies change
- **Dependencies**: No new dependencies (uses existing Beanie, pymongo)
- **Testing**: Repositories can be mocked in service tests; no MongoDB required for unit tests
- **Systems**: No infrastructure changes; behavior remains identical
