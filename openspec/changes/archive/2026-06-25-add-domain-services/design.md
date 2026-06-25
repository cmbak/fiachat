## Context

Current architecture: IngestionService calls repositories directly, building PyMongo filter dicts inline and intermingling orchestration with data access logic. No service layer exists. This works for the current scope but creates tight coupling and makes testing difficult.

**Current flow example:**
```python
# IngestionService.poll_and_process()
filters = {"status": JobStatus.PENDING, "retry_after": {"$lte": datetime.utcnow()}}
jobs = await self.job_repo.find(filters)  # filter logic lives in orchestrator
```

**Target state:** Dedicated service classes encapsulate all repository operations with semantic method names and use Beanie's Python operators.

## Goals / Non-Goals

**Goals:**
- Introduce JobService and PdfInfoService as domain-focused service layers
- Move all repository interactions out of IngestionService
- Replace PyMongo dict filters with Beanie operators throughout
- Maintain identical runtime behavior (no changes to ingestion logic or outputs)
- Improve testability through service mocking

**Non-Goals:**
- Change MongoDB schema or data model
- Modify external API contracts
- Add new ingestion logic or capabilities
- Optimize performance (refactoring only, no perf improvements expected)

## Decisions

**Decision 1: One service per repository**
- Create JobService (wraps JobRepository), PdfInfoService (wraps PdfInfoRepository)
- Each service owns all domain operations for its entity
- **Rationale**: Clear responsibility boundaries, easy to mock, matches Domain-Driven Design patterns
- **Alternative considered**: Single IngestionServiceV2 that calls both repos. Rejected—mixes concerns and doesn't improve testability.

**Decision 2: IngestionService becomes orchestrator only**
- IngestionService delegates all repository calls to JobService/PdfInfoService
- IngestionService focuses purely on workflow (which service methods to call and in what order)
- **Rationale**: Separation of concerns. Orchestration logic is distinct from domain operations.
- **Alternative considered**: Keep IngestionService as-is, add JobService/PdfInfoService alongside. Rejected—leaves scattered logic, doesn't solve the problem.

**Decision 3: Beanie Python operators instead of PyMongo dicts**
- Use `(Job.status == PENDING) & (Job.retry_after <= datetime.utcnow())` instead of `{"status": PENDING, "retry_after": {"$lte": datetime.utcnow()}}`
- Beanie supports this natively via field descriptors
- **Rationale**: More Pythonic, type-safe (IDE can verify field names), readable
- **Alternative considered**: Keep PyMongo dicts in services. Rejected—misses opportunity to improve query clarity.

**Decision 4: Services call repositories with Beanie operators**
- BaseRepository.find() accepts both dict filters and Beanie query objects
- Services build queries using operators and pass to repo.find()
- **Rationale**: No change to repository contract; Beanie handles both transparently.
- **Alternative considered**: Modify BaseRepository to only accept operators. Rejected—unnecessary breaking change to test utilities.

## Risks / Trade-offs

**[Risk] Test mocking complexity increases**
→ **Mitigation**: Establish clear fixtures for JobService/PdfInfoService in conftest.py. Tests should mock services at the IngestionService level, not repositories.

**[Risk] Beanie operator syntax might not support all query types**
→ **Mitigation**: Current scope only uses `==` and `<=` operators, both well-supported. If future queries need operators Beanie doesn't support, fall back to PyMongo dicts in that service method only.

**[Risk] More files to maintain**
→ **Mitigation**: Minimal new code. JobService and PdfInfoService are thin wrappers—most logic stays in repositories.

## Migration Plan

1. Create JobService with all Job domain methods
2. Create PdfInfoService with all PdfInfo domain methods
3. Refactor IngestionService to use these services
4. Update tests to mock services instead of repositories
5. Verify all tests pass and behavior unchanged

No rollback needed—this is a refactoring. If issues arise, revert to prior state by removing service files and reverting IngestionService.

## Open Questions

None identified. Scope is clear, dependencies are minimal, risks are manageable.
