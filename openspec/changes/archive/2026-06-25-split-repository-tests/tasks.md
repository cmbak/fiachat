## 1. Create BaseRepository Test File

- [x] 1.1 Create `python/ingester/tests/test_base_repository.py`
- [x] 1.2 Extract BaseRepository tests from lines 13–147 of `test_repositories.py`
- [x] 1.3 Include all imports needed for BaseRepository tests
- [x] 1.4 Verify file imports from `utils.py` and `conftest.py` correctly

## 2. Create JobRepository Test File

- [x] 2.1 Create `python/ingester/tests/test_job_repository.py`
- [x] 2.2 Extract JobRepository tests from lines 149–208 of `test_repositories.py`
- [x] 2.3 Include all imports needed for JobRepository tests
- [x] 2.4 Verify file imports from `utils.py` and `conftest.py` correctly

## 3. Create PdfInfoRepository Test File

- [x] 3.1 Create `python/ingester/tests/test_pdf_info_repository.py`
- [x] 3.2 Extract PdfInfoRepository tests from lines 210–251 of `test_repositories.py`
- [x] 3.3 Include all imports needed for PdfInfoRepository tests
- [x] 3.4 Verify file imports from `utils.py` and `conftest.py` correctly

## 4. Verify and Cleanup

- [x] 4.1 Run full test suite: `pytest python/ingester/tests/`
- [x] 4.2 Confirm all tests pass (no failures or new errors)
- [x] 4.3 Verify pytest auto-discovers all three new test files
- [x] 4.4 Delete `python/ingester/tests/test_repositories.py`
- [x] 4.5 Run full test suite again to confirm no imports broke

## 5. Final Verification

- [x] 5.1 Verify no test file imports from `test_repositories.py` (already confirmed: none do)
- [x] 5.2 Create commit with message "refactor: split repository tests by type"
