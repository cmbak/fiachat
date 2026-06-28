## ADDED Requirements

### Requirement: Scraper tests SHALL use ephemeral MongoDB

Scraper integration tests SHALL spin up a real MongoDB instance for each test (via testcontainers or equivalent) and tear it down after, avoiding mocks or in-memory databases.

#### Scenario: Test setup and teardown
- **WHEN** a test runs
- **THEN** a MongoDB container is started before the test
- **AND** the scraper is configured to connect to that container
- **AND** the container is stopped and cleaned up after the test
- **AND** the test sees a fresh, empty database each run

### Requirement: Scraper tests SHALL verify atomic writes

Tests SHALL verify that `PdfInfo` and `Job` records are written atomically—both succeed or both fail, never partial state.

#### Scenario: Successful atomic write test
- **WHEN** the scraper writes a document to the test MongoDB
- **THEN** both the `PdfInfo` and `Job` records exist in the database
- **AND** the `Job.document_id` matches the `PdfInfo._id`
- **AND** `Job.status` is `PENDING`
- **AND** `PdfInfo.status` is `PENDING_INDEXING`

#### Scenario: Transaction rollback on simulated failure
- **WHEN** a failure is induced after `PdfInfo` is written but before `Job` is written
- **THEN** the transaction rolls back
- **AND** neither `PdfInfo` nor `Job` records exist in the database
- **AND** no partial state is left behind

### Requirement: Scraper tests SHALL verify data correctness

Tests SHALL verify that scraped data is correctly transformed and stored in MongoDB with the right schema and formats.

#### Scenario: PdfInfo fields are correct
- **WHEN** scraper writes a document with URL and publish_date
- **THEN** the `PdfInfo` record contains the correct URL (string)
- **AND** `publish_date` is in ISO format (e.g., "2026-06-25")
- **AND** `title` field is populated (if extractable from FIA site)
- **AND** `status` is `PENDING_INDEXING`

#### Scenario: Job fields are correct
- **WHEN** scraper writes a job
- **THEN** the `Job` record has `status = PENDING`
- **AND** `attempts = 0`
- **AND** `document_id` references an existing `PdfInfo`

### Requirement: Scraper tests SHALL be runnable without external FIA website

Tests SHALL NOT make real HTTP requests to the FIA website; they SHALL use mocked responses or fixtures.

#### Scenario: Tests use fixtures or mocks for FIA responses
- **WHEN** a test runs
- **THEN** it does not make real HTTP requests to fia.com
- **AND** it uses mocked or fixture HTML responses
- **AND** the scraper pipeline is tested in isolation with known inputs
