## ADDED Requirements

### Requirement: Service accepts repositories as dependencies

The service SHALL accept JobRepository and PdfInfoRepository instances as constructor parameters.

#### Scenario: Service initialized with repositories
- **WHEN** `IngestionService(job_repo, pdf_repo)` is instantiated with repositories
- **THEN** the service stores the repositories and is ready to orchestrate ingestion

### Requirement: Service polls for eligible pending jobs

The service SHALL find all Job documents with status "pending" and retry_after <= current time.

#### Scenario: Poll finds eligible jobs
- **WHEN** `poll_and_process()` is called with eligible pending jobs in MongoDB
- **THEN** all eligible jobs are retrieved via JobRepository

#### Scenario: Backoff window prevents early retry
- **WHEN** a Job has status "pending" but retry_after is in the future
- **THEN** the job is not included in the polling results

#### Scenario: No eligible jobs
- **WHEN** `poll_and_process()` is called with no pending jobs
- **THEN** an empty list is returned and no processing occurs

### Requirement: Service marks job as processing

The service SHALL update a Job's status to "processing" before ingestion begins.

#### Scenario: Job marked processing
- **WHEN** ingestion begins for a job
- **THEN** JobRepository.update() is called to set status to "processing"

### Requirement: Service retrieves linked PDF info

The service SHALL fetch the PdfInfo document linked to each Job via document_id.

#### Scenario: Retrieve linked PDF info
- **WHEN** a job is polled with a valid document_id
- **THEN** PdfInfoRepository.get(document_id) is called and PdfInfo is returned

#### Scenario: Linked PDF info missing
- **WHEN** a job is polled but its linked PdfInfo does not exist
- **THEN** the job is marked as failed and an error is logged

### Requirement: Service marks job completed on successful ingest

The service SHALL update Job status to "completed" and PdfInfo status to "indexed" after successful PDF processing.

#### Scenario: Successful ingest updates both documents
- **WHEN** PDF ingestion (chunking, embedding, storage) succeeds
- **THEN** JobRepository.update(job_id, {"status": "completed"}) is called
- **AND** PdfInfoRepository.update(pdf_id, {"status": "indexed"}) is called

### Requirement: Service implements retry backoff on failure

The service SHALL handle job failures with exponential backoff, incrementing attempts and setting retry_after.

#### Scenario: First failure
- **WHEN** ingestion fails for a job with attempts=0
- **THEN** attempts is incremented to 1
- **AND** retry_after is set to now + 2 seconds
- **AND** status is set to "pending"
- **AND** JobRepository.update() persists these changes

#### Scenario: Second failure
- **WHEN** ingestion fails for a job with attempts=1
- **THEN** attempts is incremented to 2
- **AND** retry_after is set to now + 4 seconds
- **AND** status is set to "pending"

#### Scenario: Max attempts reached
- **WHEN** ingestion fails for a job with attempts=2
- **THEN** attempts is incremented to 3
- **AND** status is set to "failed"
- **AND** JobRepository.update() persists these changes

### Requirement: Service ensures one failure does not stop the batch

The service SHALL catch exceptions from individual job processing and continue with remaining jobs.

#### Scenario: One job fails, others continue
- **WHEN** ingestion fails for job A but job B is pending
- **THEN** job A is marked as failed/retried
- **AND** job B is still processed in the same poll cycle

### Requirement: Service processes jobs in isolation

The service SHALL wrap each job's processing in a try-except block to prevent cascading failures.

#### Scenario: Isolated error handling
- **WHEN** an exception occurs during processing of one job
- **THEN** the exception is caught and handled for that job only
- **AND** remaining jobs in the batch continue processing
