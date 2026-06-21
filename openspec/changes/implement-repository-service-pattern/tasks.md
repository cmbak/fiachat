## 1. Repository Module Setup

- [x] 1.1 Create `python/ingester/repositories/` directory
- [x] 1.2 Create `python/ingester/repositories/__init__.py`
- [x] 1.3 Create `python/ingester/repositories/base.py` with BaseRepository class

## 2. BaseRepository Implementation

- [x] 2.1 In BaseRepository, implement `__init__(self, db)` to accept and store database connection
- [x] 2.2 Implement `get(id)` method — fetches document by ID using Beanie
- [x] 2.3 Implement `find(filters)` method — finds documents matching Beanie query filters
- [x] 2.4 Implement `update(id, data)` method — updates document fields and persists
- [x] 2.5 Implement `create(data)` method — creates and persists new document
- [x] 2.6 Add docstrings to all BaseRepository methods

## 3. JobRepository Implementation

- [x] 3.1 Create `python/ingester/repositories/job_repository.py`
- [x] 3.2 Implement JobRepository class extending BaseRepository
- [x] 3.3 Set `self.model = Job` in JobRepository.__init__()
- [x] 3.4 Add docstring to JobRepository class

## 4. PdfInfoRepository Implementation

- [x] 4.1 Create `python/ingester/repositories/pdf_info_repository.py`
- [x] 4.2 Implement PdfInfoRepository class extending BaseRepository
- [x] 4.3 Set `self.model = PdfInfo` in PdfInfoRepository.__init__()
- [x] 4.4 Add docstring to PdfInfoRepository class

## 5. IngestionService Implementation

- [x] 5.1 Create `python/ingester/services/` directory
- [x] 5.2 Create `python/ingester/services/__init__.py`
- [x] 5.3 Create `python/ingester/services/ingestion_service.py`
- [x] 5.4 Implement IngestionService.__init__() accepting job_repo and pdf_repo
- [x] 5.5 Move `poll_pending_jobs()` logic from Ingester to IngestionService
- [x] 5.6 Move `_handle_failure()` logic from Ingester to IngestionService
- [x] 5.7 Update IngestionService to use repositories (job_repo.find(), job_repo.update(), pdf_repo.get(), pdf_repo.update())
- [x] 5.8 Move complex query logic into IngestionService (e.g., pending + retry_after filter)
- [x] 5.9 Add docstrings to all IngestionService methods

## 6. Ingester Refactoring

- [x] 6.1 Remove `poll_pending_jobs()` from Ingester (moved to IngestionService)
- [x] 6.2 Remove `_handle_failure()` from Ingester (moved to IngestionService)
- [x] 6.3 Remove direct MongoDB/Beanie imports from Ingester if no longer needed
- [x] 6.4 Keep PDF processing methods: `_get_pdf_chunks_from_url()`, `_generate_embeddings()`, `_store_chunks()`
- [x] 6.5 Update Ingester constructor to remove `db` parameter if no longer needed

## 7. Update main() for Dependency Injection

- [x] 7.1 In `ingester.py` main(), instantiate AsyncMongoClient and Beanie
- [x] 7.2 Create JobRepository with db: `job_repo = JobRepository(db)`
- [x] 7.3 Create PdfInfoRepository with db: `pdf_repo = PdfInfoRepository(db)`
- [x] 7.4 Create GeminiClient if not already instantiated
- [x] 7.5 Create Ingester with gemini_client and dependencies
- [x] 7.6 Create IngestionService with repositories: `service = IngestionService(job_repo, pdf_repo)`
- [x] 7.7 Call `await service.poll_and_process()` instead of `await ingester.poll_pending_jobs()`
- [x] 7.8 Verify main() wiring is correct and complete

## 8. Test Infrastructure Setup

- [x] 8.1 Add pytest, pytest-asyncio, pytest-mock to `python/ingester/requirements.txt` (if not already present)
- [x] 8.2 Create `python/ingester/tests/test_repositories.py` for repository tests
- [x] 8.3 Create `python/ingester/tests/test_ingestion_service.py` for service tests
- [x] 8.4 Create shared test fixtures in `python/ingester/tests/conftest.py`

## 9. BaseRepository Unit Tests

- [x] 9.1 Test BaseRepository.get() with valid ID returns document
- [x] 9.2 Test BaseRepository.get() with invalid ID returns None
- [x] 9.3 Test BaseRepository.find() with filters returns list of matching documents
- [x] 9.4 Test BaseRepository.find() with no matches returns empty list
- [x] 9.5 Test BaseRepository.update() modifies and persists document fields
- [x] 9.6 Test BaseRepository.update() with invalid ID raises error
- [x] 9.7 Test BaseRepository.create() persists new document and returns it

## 10. JobRepository Unit Tests

- [x] 10.1 Test JobRepository.get() returns Job document
- [x] 10.2 Test JobRepository.find({"status": "pending"}) returns pending jobs
- [x] 10.3 Test JobRepository.find() with complex filters (status + retry_after)
- [x] 10.4 Test JobRepository.update() changes job status
- [x] 10.5 Test JobRepository.update() changes attempts and retry_after
- [x] 10.6 Test JobRepository.create() creates new job with all fields

## 11. PdfInfoRepository Unit Tests

- [x] 11.1 Test PdfInfoRepository.get() returns PdfInfo document
- [x] 11.2 Test PdfInfoRepository.find({"status": "indexed"}) returns indexed documents
- [x] 11.3 Test PdfInfoRepository.find() with complex filters
- [x] 11.4 Test PdfInfoRepository.update() changes pdf_info status
- [x] 11.5 Test PdfInfoRepository.update() changes other fields
- [x] 11.6 Test PdfInfoRepository.create() creates new document with all fields

## 12. IngestionService Unit Tests (Mocked Repositories)

- [x] 12.1 Create fixture for mocked JobRepository
- [x] 12.2 Create fixture for mocked PdfInfoRepository
- [x] 12.3 Create fixture for IngestionService with mocked repositories
- [x] 12.4 Test poll_and_process() finds eligible jobs (status=pending, retry_after<=now)
- [x] 12.5 Test poll_and_process() skips jobs in backoff window (retry_after in future)
- [x] 12.6 Test poll_and_process() marks job as PROCESSING before ingest
- [x] 12.7 Test poll_and_process() retrieves linked PdfInfo for each job
- [x] 12.8 Test poll_and_process() handles missing PdfInfo (marks job failed)
- [x] 12.9 Test poll_and_process() marks job COMPLETED and pdf_info INDEXED on success
- [x] 12.10 Test _handle_failure() with attempts=0: increments to 1, sets retry_after=now+2s, status=PENDING
- [x] 12.11 Test _handle_failure() with attempts=1: increments to 2, sets retry_after=now+4s, status=PENDING
- [x] 12.12 Test _handle_failure() with attempts=2: increments to 3, status=FAILED
- [x] 12.13 Test retry backoff is exponential (2^attempts)
- [x] 12.14 Test job isolation: one job failure doesn't stop others
- [x] 12.15 Test error handling: exception in one job is caught and handled without propagating
- [x] 12.16 Test that verify repository methods are called with correct parameters

## 13. Parametrized and DRY Tests

- [x] 13.1 Parametrize retry backoff tests for attempts 0, 1, 2 with expected delays
- [x] 13.2 Create helper function `make_job()` for test job creation
- [x] 13.3 Create helper function `make_pdf_info()` for test PDF info creation
- [x] 13.4 Use fixtures for common mocks and test data

## 14. Update Existing Tests

- [x] 14.1 Update existing retry tests to use IngestionService._handle_failure() instead of Ingester
- [x] 14.2 Update existing job isolation test to use IngestionService.poll_and_process()
- [x] 14.3 Update existing successful ingest test to use mocked repositories
- [x] 14.4 Update existing backoff window test to use IngestionService
- [x] 14.5 Ensure all existing tests pass with mocked repositories (no MongoDB)

## 15. Verification and Documentation

- [x] 15.1 Run `pytest python/ingester/tests/` — all tests pass without MongoDB
- [x] 15.2 Verify pytest coverage is adequate for repositories and service
- [x] 15.3 Verify all repository and service methods have docstrings
- [x] 15.4 Verify no direct Ingester.poll_pending_jobs() or ._handle_failure() calls remain (all moved to service)
- [x] 15.5 Verify repositories are only called from IngestionService, not from Ingester
- [x] 15.6 Run application with real MongoDB — behavior is identical to previous implementation
- [x] 15.7 Verify external interface unchanged (CLI works, same config vars)
- [x] 15.8 Document testing strategy in code comments if needed
