## Context

The current `python/ingester/tests/test_repositories.py` file contains ~250 lines of test code organized by comment headers into three logical sections:
- BaseRepository tests (lines 13–147)
- JobRepository tests (lines 149–208)
- PdfInfoRepository tests (lines 210–251)

Shared utilities (`utils.py`, `conftest.py`) and test dependencies are already modular. Pytest auto-discovers test files with `test_*.py` naming. No files import directly from `test_repositories.py`, making the refactor safe.

## Goals / Non-Goals

**Goals:**
- Split monolithic test file into three focused files organized by repository type
- Improve developer navigation and code review experience
- Maintain 100% test coverage and behavior (no tests added or removed)
- Follow Python testing conventions (one concern per test file)

**Non-Goals:**
- Introduce class-based test organization or fixtures (keep flat async functions)
- Modify or enhance the tests themselves
- Change shared utilities or test infrastructure
- Add new test cases or requirements

## Decisions

**Decision 1: File-per-repository-type**
- Create `test_base_repository.py`, `test_job_repository.py`, `test_pdf_info_repository.py`
- Each file contains only tests for its corresponding repository
- **Rationale**: Clear 1:1 mapping between test file and repository type. Easy to find and modify tests for a specific repository. Aligns with Python convention.
- **Alternative considered**: Nested class-based organization (TestBaseRepository, TestJobRepository, etc.). Rejected because flat functions are simpler and already your convention.

**Decision 2: Shared utilities remain central**
- Keep `utils.py` (mock factories) and `conftest.py` (fixtures) unchanged
- All three new test files import from these shared modules
- **Rationale**: No duplication, single source of truth for test helpers. Easier to maintain factory functions and fixtures across multiple test files.
- **Alternative considered**: Duplicate utilities into each test file. Rejected due to maintenance overhead.

**Decision 3: Delete original file after split**
- Remove `test_repositories.py` once all tests are migrated
- **Rationale**: Avoid confusion, reduce cognitive overhead of parallel files
- **Alternative considered**: Keep both files during transition. Rejected because it creates risk of divergent tests and makes the refactor feel incomplete.

## Risks / Trade-offs

**[Risk] Test discovery during migration**
→ **Mitigation**: Pytest will discover tests from both old and new files during the split. To avoid running tests twice, delete the old file immediately after creating the three new files.

**[Risk] Import paths if tests reference each other**
→ **Mitigation**: Confirmed that no test files import from `test_repositories.py`. Each new file has isolated imports (from production code and shared utils only).

**[Risk] Fixture interdependencies**
→ **Mitigation**: Reviewed `conftest.py` fixtures. None are repository-specific or coupled. All three new files can safely share the same fixtures.

## Migration Plan

1. Extract BaseRepository tests → `test_base_repository.py`
2. Extract JobRepository tests → `test_job_repository.py`
3. Extract PdfInfoRepository tests → `test_pdf_info_repository.py`
4. Run full test suite to confirm all tests pass
5. Delete `test_repositories.py`
6. Verify no test file imports from the deleted file (already confirmed)

No rollback needed—the refactor is purely organizational. If issues arise, recreate `test_repositories.py` by combining the three new files.
