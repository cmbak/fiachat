## ADDED Requirements

### Requirement: Worker initialises once and polls for pending jobs
The system SHALL initialise the MongoDB connection and Beanie ODM once at startup, then poll for pending jobs. A job is eligible for pickup when its status is `pending` and `retry_after` is less than or equal to the current UTC time.

#### Scenario: Startup initialisation
- **WHEN** the worker process starts
- **THEN** `init_beanie` is called exactly once before any polling begins

#### Scenario: Job eligibility filter
- **WHEN** the worker polls for jobs
- **THEN** only jobs with `status == pending` AND `retry_after <= utcnow()` are returned

### Requirement: Each job is processed in isolation
The system SHALL process each job inside its own try/except block so that an exception in one job does not prevent remaining jobs in the same poll cycle from being processed.

#### Scenario: One job fails, others continue
- **WHEN** a batch of pending jobs is polled and one raises an exception during ingestion
- **THEN** the failing job's error is handled and the remaining jobs are still attempted

### Requirement: Successful ingestion updates both Job and PdfInfo
After all chunks are embedded and stored, the system SHALL mark the `Job` as `completed` and the linked `PdfInfo` as `indexed`.

#### Scenario: Successful ingest
- **WHEN** all chunks for a job are embedded and written to the vector collection
- **THEN** `Job.status` is set to `completed`
- **THEN** `PdfInfo.status` is set to `indexed`

### Requirement: Failed jobs retry with exponential backoff
On ingestion failure the system SHALL increment `Job.attempts`, set `Job.retry_after` to `utcnow() + 2^attempts seconds`, and reset `Job.status` to `pending`. Once `attempts` reaches 3 the job SHALL be set to `failed` and not retried.

#### Scenario: First failure
- **WHEN** ingestion fails and `attempts` is currently 0
- **THEN** `attempts` becomes 1, `retry_after` is set to `utcnow() + 2s`, `status` remains `pending`

#### Scenario: Failure reaches max attempts
- **WHEN** ingestion fails and `attempts` is already 2
- **THEN** `attempts` becomes 3, `status` is set to `failed`, `retry_after` is not updated

### Requirement: Embeddings are generated with correct model and task type
The system SHALL generate embeddings using the `gemini-embedding-2` model at 768 output dimensions with task type `RETRIEVAL_DOCUMENT`.

#### Scenario: Embedding call parameters
- **WHEN** chunks are submitted for embedding
- **THEN** the API call specifies model `gemini-embedding-2`, `output_dimensionality=768`, and task type `RETRIEVAL_DOCUMENT`

### Requirement: Embedded chunks are stored with the correct schema
The system SHALL write one document per chunk to the MongoDB vector collection with fields `text` (string), `embedding` (array of 768 floats), and `publishTime` (datetime from `PdfInfo.publish_date`).

#### Scenario: Document shape in vector collection
- **WHEN** a chunk is stored after embedding
- **THEN** the document in the vector collection has `text`, `embedding` (length 768), and `publishTime` fields

### Requirement: Configuration is read from environment variables
The system SHALL read `MONGODB_CONNECTION_STRING`, `MONGODB_DATABASE_NAME`, and `GEMINI_API_KEY` from environment variables. The worker SHALL not start if any required variable is absent.

#### Scenario: Missing environment variable
- **WHEN** a required environment variable is not set
- **THEN** the worker raises an error and exits before attempting to connect

### Requirement: Text splitter uses explicit chunk parameters
The system SHALL split PDF markdown using `MarkdownTextSplitter` with `chunk_size=1000` and `chunk_overlap=200`.

#### Scenario: Chunk size applied
- **WHEN** a PDF is converted to markdown and split
- **THEN** no chunk exceeds 1000 characters and consecutive chunks share 200 characters of overlap
