## Why

Repository operations and filter logic are currently scattered throughout IngestionService, mixing data access concerns with orchestration logic. This makes the code harder to test, reuse, and reason about. Introducing a service layer with semantic method names (e.g., `find_eligible_pending_jobs()`) clarifies business intent, enables dependency injection for testing, and makes the codebase more maintainable as complexity grows.

## What Changes

- Create `JobService` wrapping `JobRepository` with semantic methods for all Job domain operations (find eligible jobs, mark processing, mark completed, mark failed, schedule retry)
- Create `PdfInfoService` wrapping `PdfInfoRepository` with methods for PDF info operations (get by ID, mark indexed)
- Refactor `IngestionService` to delegate all repository interactions to these services, becoming a pure orchestrator
- Replace PyMongo dict-based filters throughout with Beanie's Python operators: `(Job.status == PENDING) & (Job.retry_after <= now())` instead of `{"status": PENDING, "retry_after": {"$lte": now()}}`
- Update test fixtures and test files to mock services instead of repositories

## Capabilities

### New Capabilities
- `job-service-layer`: Encapsulates Job domain operations with semantic query and state-change methods
- `pdf-info-service-layer`: Encapsulates PdfInfo domain operations

### Modified Capabilities
<!-- None - this is internal refactoring with no change to external behavior -->

## Impact

- **Code organization**: Repository operations isolated in dedicated service classes
- **Testability**: Services can be mocked independently; domain logic is unit-testable
- **Query syntax**: Beanie operators provide type-safe, Pythonic alternative to PyMongo dicts
- **IngestionService**: Simplified to orchestration only (no direct repository coupling)
- **No external impact**: Ingestion behavior and output remain identical
