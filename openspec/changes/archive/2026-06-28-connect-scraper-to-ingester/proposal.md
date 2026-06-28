## Why

The scraper extracts document URLs and metadata but doesn't persist them anywhere. The ingester needs a queue of work to process. This change connects the two services via MongoDB, establishing a reliable handoff: scraper writes `PdfInfo` + `Job` records atomically, and ingester polls for pending jobs, processes them, and updates their status.

## What Changes

- **Scraper**: Add a MongoDB pipeline that writes scraped documents atomically (one `PdfInfo` record for metadata, one `Job` record with `PENDING` status)
- **Scraper entrypoint**: Add a cron-friendly CLI that runs the scraper once and exits
- **Ingester entrypoint**: Add a cron-friendly CLI that polls for pending jobs once and exits
- **Integration tests**: Add ephemeral MongoDB tests for both scraper and ingester

## Capabilities

### New Capabilities
- `scraper-mongodb-persistence`: Atomically write scraped PDF metadata and job records to MongoDB
- `scraper-cron-entrypoint`: CLI entrypoint for running the scraper as a cron job
- `ingester-cron-entrypoint`: CLI entrypoint for running the ingester as a cron job
- `ingester-integration-tests`: Integration tests for ingester with ephemeral MongoDB

### Modified Capabilities
- `scraper-integration-tests`: Add ephemeral MongoDB tests for scraper

## Impact

- **Code**: `scraper/scraper/pipelines.py` (MongoDB pipeline), `python/ingester/ingester.py` (cron entrypoint)
- **Dependencies**: testcontainers (for ephemeral MongoDB in tests)
- **Data model**: No changes to existing `PdfInfo`, `Job` schemas
- **Deployment**: Both services now need cron configuration instead of daemon processes
