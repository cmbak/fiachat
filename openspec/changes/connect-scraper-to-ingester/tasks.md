## 1. Setup and Dependencies

- [x] 1.1 Add `testcontainers` dependency to Python requirements (for ephemeral MongoDB in tests)
- [x] 1.2 Create `scraper/cli.py` module with click or argparse CLI framework
- [x] 1.3 Create shared config module for reading MongoDB URI and other settings from environment

## 2. Scraper MongoDB Pipeline

- [x] 2.1 Update `scraper/scraper/items.py` to define `ScrapedPdfItem` with fields: url, title, publish_date
- [x] 2.2 Implement `MongoPipeline` class in `scraper/scraper/pipelines.py` with dependency-injected MongoDB URI
- [x] 2.3 Implement atomic write method in `MongoPipeline` that writes `PdfInfo` and `Job` in a single transaction
- [x] 2.4 Update `scraper/scraper/settings.py` to register `MongoPipeline` and configure it with `MONGO_URI` from environment
- [x] 2.5 Refactor `DocumentsSpider` to yield `ScrapedPdfItem` objects instead of storing in memory

## 3. Scraper Cron Entrypoint

- [x] 3.1 Create `scraper/cli.py` with `run` subcommand that executes Scrapy spider and exits
- [x] 3.2 Implement configuration loading in CLI (read `MONGO_URI` from environment, pass to Scrapy settings)
- [x] 3.3 Add error handling and logging to CLI (log to stdout/stderr on success/failure)
- [x] 3.4 Add exit codes: 0 for success, non-zero for errors
- [ ] 3.5 Test CLI manually: `python -m scraper.cli run` should scrape and write to MongoDB

## 4. Ingester Cron Entrypoint

- [x] 4.1 Refactor `python/ingester/ingester.py` `main()` to call `IngestionService.poll_and_process()` once and exit
- [x] 4.2 Ensure ingester reads MongoDB URI and other config from environment variables
- [x] 4.3 Add logging to ingester: progress (PENDING → PROCESSING → COMPLETED/FAILED) and summary
- [x] 4.4 Add exit codes: 0 for success (even if some jobs failed), non-zero for fatal errors (e.g., MongoDB unavailable)
- [ ] 4.5 Test CLI manually: `python python/ingester/ingester.py` should poll once and exit

## 5. Scraper Integration Tests

- [ ] 5.1 Create `scraper/tests/conftest.py` with pytest fixtures for ephemeral MongoDB (testcontainers)
- [ ] 5.2 Create `scraper/tests/test_mongodb_pipeline.py` with test for atomic write (both `PdfInfo` and `Job` written)
- [ ] 5.3 Add test for transaction rollback on failure (neither document exists after rollback)
- [ ] 5.4 Add test for data correctness: verify `PdfInfo` and `Job` schema, field types, and values
- [ ] 5.5 Create `scraper/tests/fixtures/` with mocked FIA HTML responses for tests
- [ ] 5.6 Add end-to-end scraper test: scrape with mocked FIA responses, verify data written to test MongoDB

## 6. Ingester Integration Tests

- [ ] 6.1 Update `python/ingester/tests/conftest.py` to include ephemeral MongoDB fixture (if not already present)
- [ ] 6.2 Create `python/ingester/tests/test_end_to_end.py` for end-to-end ingestion test
- [ ] 6.3 Add test: insert `PdfInfo` + `Job`, run ingester, verify job → COMPLETED and PdfInfo → INDEXED
- [ ] 6.4 Add test: job fails, attempts incremented, status remains PENDING (for retry)
- [ ] 6.5 Add test: job fails 3 times, status → FAILED
- [ ] 6.6 Add test: verify vector collection contains correct chunks with embeddings and publishTime
- [ ] 6.7 Mock PDF download responses in tests (no real HTTP requests to external PDFs)
- [ ] 6.8 Mock Gemini embedding API calls in tests (use test vectors)

## 7. Documentation and Cleanup

- [ ] 7.1 Update README.md with cron job examples (scraper daily, ingester every 5 minutes)
- [ ] 7.2 Document MongoDB schema and transaction requirements in README or CLAUDE.md
- [ ] 7.3 Remove old .NET endpoints: `EmbeddingGeneratorService`, `PublishedDocumentsService`, `POST /api/ai/create` (per CLAUDE.md)
- [ ] 7.4 Run all tests: `pytest python/ingester/tests/ scraper/tests/`
- [ ] 7.5 Verify both cron entrypoints work: scraper and ingester run once and exit successfully
