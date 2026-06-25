## Why

The `test_repositories.py` file has grown to 250+ lines, mixing tests for three distinct repository types (BaseRepository, JobRepository, PdfInfoRepository) into one file. This creates cognitive load when working on a specific repository—developers have to search or scroll to find the tests they need. Splitting by repository type follows Python testing conventions and makes the test suite easier to navigate and maintain.

## What Changes

- Split `python/ingester/tests/test_repositories.py` into three focused test files:
  - `test_base_repository.py` — tests for BaseRepository
  - `test_job_repository.py` — tests for JobRepository
  - `test_pdf_info_repository.py` — tests for PdfInfoRepository
- Retain shared utilities in `utils.py` and `conftest.py` (no changes)
- Maintain flat async function test structure (no class-based organization)
- Delete the original `test_repositories.py` file

## Capabilities

### New Capabilities
<!-- None — this is a refactoring, not a new feature -->

### Modified Capabilities
<!-- None — test organization changes do not affect external behavior -->

## Impact

- **Test organization**: Clearer separation of concerns, easier navigation
- **Developer experience**: Faster to locate and work on tests for a specific repository
- **No API changes**: User-facing or internal APIs are unaffected
- **No behavioral changes**: All existing tests pass with the same semantics
