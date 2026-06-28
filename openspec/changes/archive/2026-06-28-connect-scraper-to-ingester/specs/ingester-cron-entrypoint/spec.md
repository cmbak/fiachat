## ADDED Requirements

### Requirement: Ingester SHALL have a CLI entrypoint for cron execution

The ingester SHALL provide a command-line interface that polls for pending jobs once, processes all of them, and exits cleanly. The entrypoint SHALL NOT loop or daemonize.

#### Scenario: Ingester runs once, processes all pending jobs, and exits
- **WHEN** the ingester is invoked via `python python/ingester/ingester.py` (or similar CLI command)
- **THEN** it polls MongoDB for all `Job` records with status `PENDING`
- **AND** processes each job in sequence (downloads PDF, chunks, generates embeddings, stores vectors)
- **AND** updates each job's status to `COMPLETED` (or `FAILED` after max retries)
- **AND** updates the corresponding `PdfInfo.status` to `INDEXED` on successful completion
- **AND** exits with status code 0 on success
- **AND** does not remain running or polling

#### Scenario: Ingester handles connection errors gracefully
- **WHEN** the MongoDB connection fails during processing
- **THEN** the ingester logs the error to stdout/stderr
- **AND** exits with a non-zero status code
- **AND** leaves the failed job marked as `PENDING` (or incremented attempt count) for retry by next cron run

#### Scenario: Ingester handles job-specific failures
- **WHEN** a job fails (e.g., PDF download timeout, invalid PDF, embedding API error)
- **THEN** the ingester increments the job's `attempts` field
- **AND** if `attempts >= 3`, marks the job as `FAILED`
- **AND** if `attempts < 3`, marks the job as `PENDING` (ready for next cron run)
- **AND** continues processing remaining jobs
- **AND** exits with status code 0 (partial success is acceptable)

### Requirement: Ingester SHALL read configuration from environment

The ingester SHALL read configuration (MongoDB URI, Gemini API key, etc.) from environment variables or config files, not hardcoded values.

#### Scenario: Ingester reads configuration from environment
- **WHEN** environment variables are set (`MONGO_URI`, `GEMINI_API_KEY`, etc.)
- **THEN** the ingester uses those values to connect and authenticate
- **AND** does not require changes to code or config files

### Requirement: Ingester SHALL log progress and errors

The ingester SHALL log to stdout/stderr (not structured logging) with clear messages indicating:
- When ingestion starts and completes
- For each job: URL being processed, status updates (PROCESSING → COMPLETED/FAILED)
- Any errors that occur for specific jobs

#### Scenario: Ingester logs job progress
- **WHEN** processing a job
- **THEN** the ingester logs "Processing job <id>: <pdf_url>"
- **AND** logs "Job <id> completed successfully" on success
- **AND** logs "Job <id> failed after 3 attempts: <error_reason>" on failure

#### Scenario: Ingester logs completion summary
- **WHEN** all jobs are processed
- **THEN** the ingester outputs a summary like "Processed 5 jobs: 4 completed, 1 failed"
- **AND** logs are human-readable (not JSON)
