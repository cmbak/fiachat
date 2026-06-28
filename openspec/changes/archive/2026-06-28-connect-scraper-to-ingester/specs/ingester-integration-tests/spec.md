## ADDED Requirements

### Requirement: Ingester tests SHALL use ephemeral MongoDB

Ingester integration tests SHALL spin up a real MongoDB instance for each test (via testcontainers or equivalent) and tear it down after, verifying actual MongoDB and transaction behavior.

#### Scenario: Test setup and teardown
- **WHEN** a test runs
- **THEN** a MongoDB container is started before the test
- **AND** the ingester is configured to connect to that container
- **AND** the container is stopped and cleaned up after the test
- **AND** the test sees a fresh, empty database each run

### Requirement: Ingester tests SHALL verify end-to-end job processing

Tests SHALL verify that the ingester correctly processes jobs written by the scraper: downloading PDFs, chunking, generating embeddings, and updating status.

#### Scenario: Ingester processes a valid job
- **WHEN** a `PdfInfo` and `Job` record are inserted into the test MongoDB
- **AND** the ingester's `poll_and_process()` is called
- **THEN** the ingester downloads the PDF from the URL in `PdfInfo`
- **AND** chunks the PDF into markdown chunks
- **AND** generates embeddings via Gemini for each chunk
- **AND** stores the chunks and embeddings in the vector collection
- **AND** updates `Job.status` to `COMPLETED`
- **AND** updates `PdfInfo.status` to `INDEXED`

#### Scenario: Ingester retries failed jobs
- **WHEN** a job fails (e.g., PDF download timeout, embedding API error)
- **THEN** the ingester increments `Job.attempts`
- **AND** marks `Job.status` as `PENDING` (for retry on next run)
- **AND** continues processing remaining jobs
- **WHEN** the job is retried and succeeds
- **THEN** it is marked `COMPLETED` as above

#### Scenario: Ingester marks jobs as FAILED after max attempts
- **WHEN** a job fails `attempts >= 3` times
- **THEN** the ingester marks `Job.status` as `FAILED`
- **AND** does not continue retrying
- **AND** leaves `PdfInfo.status` as `PENDING_INDEXING` (not indexed)

### Requirement: Ingester tests SHALL NOT mock MongoDB operations

Tests SHALL use real MongoDB operations (not mocks) to verify actual transaction and query behavior.

#### Scenario: Tests interact with real MongoDB
- **WHEN** a test runs
- **THEN** it uses the real `AsyncMongoClient` to connect to the test container
- **AND** performs real insert, update, and query operations
- **AND** verifies actual MongoDB state (not mocked state)

### Requirement: Ingester tests SHALL use fixtures for PDF data

Tests SHALL NOT make real HTTP requests to PDF URLs; they SHALL use mocked responses, fixtures, or local test PDFs.

#### Scenario: Tests use mocked PDF responses
- **WHEN** the ingester attempts to download a PDF
- **THEN** it receives a mocked or fixture PDF (not a real HTTP request)
- **AND** processes it through the chunking and embedding pipeline
- **AND** verifies the correct chunks and embeddings are stored

### Requirement: Ingester tests SHALL verify vector storage

Tests SHALL verify that embedded chunks are correctly stored in the vector collection with proper schema.

#### Scenario: Vector collection contains correct documents
- **WHEN** ingester processes a job successfully
- **THEN** the vector collection contains documents with fields:
  - `text` (string): The chunk text
  - `embedding` (list of floats): The embedding vector
  - `publishTime` (datetime): The publication date from `PdfInfo.publish_date`
- **AND** the number of documents matches the number of chunks from the PDF
