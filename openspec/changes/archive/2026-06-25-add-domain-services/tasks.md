## 1. Create JobService

- [x] 1.1 Create `python/ingester/services/job_service.py`
- [x] 1.2 Implement `JobService.__init__(job_repo)` to wrap JobRepository
- [x] 1.3 Implement `find_eligible_pending_jobs()` using Beanie operators: `(Job.status == PENDING) & (Job.retry_after <= datetime.utcnow())`
- [x] 1.4 Implement `mark_processing(job_id)` to update status to PROCESSING
- [x] 1.5 Implement `mark_completed(job_id)` to update status to COMPLETED
- [x] 1.6 Implement `mark_failed(job_id, attempts)` to update status to FAILED
- [x] 1.7 Implement `mark_pending_with_retry(job_id, attempts, retry_after)` to reset job status and set retry time

## 2. Create PdfInfoService

- [x] 2.1 Create `python/ingester/services/pdf_info_service.py`
- [x] 2.2 Implement `PdfInfoService.__init__(pdf_repo)` to wrap PdfInfoRepository
- [x] 2.3 Implement `get_by_id(pdf_id)` to retrieve PdfInfo by ID
- [x] 2.4 Implement `mark_indexed(pdf_id)` to update status to INDEXED

## 3. Refactor IngestionService

- [x] 3.1 Update IngestionService `__init__()` to accept job_service and pdf_info_service instead of repositories
- [x] 3.2 Refactor `poll_and_process()` to call `job_service.find_eligible_pending_jobs()` instead of building filter dict
- [x] 3.3 Refactor `_process_job()` to use `job_service.mark_processing()` instead of `job_repo.update()`
- [x] 3.4 Refactor `_process_job()` to use `pdf_info_service.get_by_id()` instead of `pdf_repo.get()`
- [x] 3.5 Refactor `_process_job()` to use `job_service.mark_completed()` and `pdf_info_service.mark_indexed()` instead of `repo.update()` calls
- [x] 3.6 Refactor `_handle_failure()` to use `job_service.mark_failed()` and `job_service.mark_pending_with_retry()` instead of `job_repo.update()` calls

## 4. Update Main Entry Point

- [x] 4.1 Update `ingester.py` `main()` to instantiate JobService and PdfInfoService
- [x] 4.2 Update IngestionService instantiation to pass services instead of repositories

## 5. Update Tests

- [x] 5.1 Update `test_ingestion_service.py` to create mock JobService and PdfInfoService fixtures
- [x] 5.2 Update `test_ingestion_service.py` test assertions to verify service method calls instead of repository calls
- [x] 5.3 Create `test_job_service.py` to unit-test JobService methods (find_eligible_pending_jobs, mark_* methods)
- [x] 5.4 Create `test_pdf_info_service.py` to unit-test PdfInfoService methods (get_by_id, mark_indexed)
- [x] 5.5 Update conftest.py to add mock_job_service and mock_pdf_info_service fixtures if needed

## 6. Verify and Cleanup

- [x] 6.1 Run all tests: `pytest python/ingester/tests/`
- [x] 6.2 Confirm all tests pass and no behavior changes
- [x] 6.3 Verify Beanie operators work correctly in service filter methods
- [x] 6.4 Check for any remaining direct repository calls in IngestionService or entry points

