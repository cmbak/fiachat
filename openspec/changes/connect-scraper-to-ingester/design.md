## Context

The scraper (Scrapy-based) currently extracts `(url, publish_date)` tuples from FIA website and stores them in memory. The ingester (Python async service) polls MongoDB for `Job` records with status `PENDING`, then processes them.

**Current gap:** No connection between scraper output and ingester input. Scraped data is lost on process exit.

**Architectural constraints:**
- MongoDB is the shared data store
- Scraper and ingester are separate processes
- Both need cron-friendly entrypoints (run once, exit)
- Data consistency is critical (can't lose documents or create orphaned jobs)

## Goals / Non-Goals

**Goals:**
- Scraper writes `PdfInfo` + `Job` records atomically to MongoDB (all-or-nothing)
- Ingester polls for and processes pending jobs via existing `IngestionService`
- Both services have cron-compatible CLI entrypoints (run once, exit)
- Integration tests verify atomic transactions and job handoff with real MongoDB

**Non-Goals:**
- Daemon mode (background polling) for either service
- Message queues or event-driven architecture
- Structured logging or telemetry (stdout/stderr only for now)
- Retry logic in scraper (if write fails, rely on cron re-run)

## Decisions

### 1. Atomic Writes via MongoDB Transaction

**Decision:** Scraper writes `PdfInfo` + `Job` in a single MongoDB transaction.

**Rationale:** If scraper crashes after writing `PdfInfo` but before `Job`, an orphaned document sits in the database forever. A transaction guarantees atomicity: either both succeed or both roll back, avoiding inconsistent state.

**Implementation:**
```python
async def write_pdf_and_job(db, pdf_info_data, job_data):
    async with await db.client.start_session() as session:
        async with session.start_transaction():
            # Write PdfInfo
            pdf_result = await db.pdf_info.insert_one(pdf_info_data, session=session)
            pdf_id = pdf_result.inserted_id
            
            # Write Job with reference to PdfInfo
            job_data['document_id'] = pdf_id
            await db.jobs.insert_one(job_data, session=session)
```

**Alternatives considered:**
- Two separate writes (simpler, but risks orphaned documents; rejected)
- Dual-write with cleanup job (complex, harder to reason about; rejected)

### 2. Scraper Dependency Injection for Testability

**Decision:** Scraper pipeline accepts MongoDB URI as constructor parameter, not hardcoded.

**Rationale:** Enables integration tests to inject a test MongoDB instance without changing code.

**Implementation:**
```python
class MongoPipeline:
    def __init__(self, mongo_uri: str):
        self.mongo_uri = mongo_uri
    
    @classmethod
    def from_crawler(cls, crawler):
        return cls(mongo_uri=crawler.settings.get('MONGO_URI'))
```

**Alternatives considered:**
- Read from environment variable only (works, but less flexible; acceptable)
- Mock MongoDB entirely (faster tests, but doesn't validate actual driver behavior; rejected)

### 3. Integration Tests Verify Atomic Transactions

**Decision:** Integration tests use real ephemeral MongoDB (testcontainers) to verify:
- Scraper writes both `PdfInfo` and `Job` together
- If write fails halfway, neither document exists (rollback)
- Ingester can read the written records and process them correctly

**Rationale:** Tests the actual MongoDB transaction behavior, not scheduling. No mocks = high confidence in data consistency.

**Test scenarios:**
```python
async def test_scraper_writes_pdf_and_job_atomically():
    # Scraper writes PdfInfo + Job
    # Assert both exist in DB, with correct relationship

async def test_scraper_transaction_rollback_on_failure():
    # Induce failure after PdfInfo write but before Job write
    # Assert neither document exists (transaction rolled back)

async def test_ingester_processes_job_from_scraper():
    # Insert PdfInfo + Job via scraper's write method
    # Run ingester.poll_and_process()
    # Assert Job status changed to COMPLETED, PdfInfo.status to INDEXED
```

**Alternatives considered:**
- mongomock (pure Python mock, no Docker; acceptable for unit tests, too limited for transaction behavior)
- Test against real Atlas (no cleanup, costs, flaky; rejected)

### 4. Cron Entrypoints (Single-Run, No Loop)

**Decision:** Both scraper and ingester exit after one run. External cron scheduler decides when to re-run.

**Rationale:** 
- Simpler implementation (no polling loop, no graceful shutdown logic)
- Easier to reason about failure modes (cron handle retries)
- Standard Unix philosophy (do one thing well, exit cleanly)

**Scraper entrypoint:**
```bash
python -m scraper.cli run  # Scrapes FIA, writes to MongoDB, exits
```

**Ingester entrypoint:**
```bash
python python/ingester/ingester.py  # Polls once, processes all pending jobs, exits
```

**Cron config (examples):**
```bash
# Run scraper daily at 00:00 UTC
0 0 * * * cd /app && python -m scraper.cli run

# Run ingester every 5 minutes
*/5 * * * * cd /app && python python/ingester/ingester.py
```

**Alternatives considered:**
- Long-running daemon with internal polling loop (lower latency, more operational overhead; defer)
- Event-driven via message queue (overkill for current scale; defer)

## Risks / Trade-offs

| Risk | Mitigation |
|------|-----------|
| **MongoDB transaction performance**: Transactions add latency and locking overhead. | Scraper is I/O-bound (downloading PDFs), not database-bound. Transaction cost is negligible. |
| **Cron timing skew**: If scraper takes 10min and ingester runs every 5min, they compete for DB resources. | Schedule with buffer: scraper at 00:00, ingester at 02:00. Cron is deterministic; monitor first run. |
| **Failed writes not retried**: If scraper crashes during transaction, data is lost until next cron run (up to 24 hours). | Acceptable for daily scraper. If tighter SLA needed, add retry logic later. |
| **Test infrastructure**: testcontainers depends on Docker. If Docker unavailable, tests cannot run. | Clearly document dependency in README. Works for local + CI (assume Docker available). |

## Migration Plan

1. **Phase 1**: Add MongoDB pipeline to scraper, dependency-inject URI
2. **Phase 2**: Add scraper cron entrypoint (`scraper/cli.py`)
3. **Phase 3**: Refactor ingester entrypoint to be cron-friendly (already mostly done)
4. **Phase 4**: Add integration tests (scraper + ingester with ephemeral MongoDB)
5. **Phase 5**: Remove old .NET endpoints (`EmbeddingGeneratorService`, `PublishedDocumentsService`) per CLAUDE.md

**Rollback**: Revert to old flow (no MongoDB writes) by not running cron jobs. No data migration needed.

## Open Questions

- Should scraper skip documents it has already scraped before (dedup via URL hash)? → Defer; first version can re-scrape all each run
- Should we log to structured logging service? → No, stdout/stderr for now per requirements
