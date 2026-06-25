# Job Service Layer

## Requirements

### Requirement: Find eligible pending jobs
The system SHALL provide a method to find all Job documents that are ready for processing (status PENDING and retry_after in the past).

#### Scenario: Retrieve eligible jobs when present
- **WHEN** find_eligible_pending_jobs() is called
- **THEN** return all Job documents with status=PENDING and retry_after <= current time

#### Scenario: Return empty list when no eligible jobs
- **WHEN** find_eligible_pending_jobs() is called and no pending jobs exist
- **THEN** return empty list

### Requirement: Mark job as processing
The system SHALL provide a method to update a job's status to PROCESSING.

#### Scenario: Mark single job as processing
- **WHEN** mark_processing(job_id) is called
- **THEN** update the job's status field to PROCESSING and persist to database

### Requirement: Mark job as completed
The system SHALL provide a method to update a job's status to COMPLETED.

#### Scenario: Mark single job as completed
- **WHEN** mark_completed(job_id) is called
- **THEN** update the job's status field to COMPLETED and persist to database

### Requirement: Mark job as failed
The system SHALL provide a method to update a job's status to FAILED with attempt count.

#### Scenario: Mark job as failed with attempts
- **WHEN** mark_failed(job_id) is called
- **THEN** increment the job's attempt count, update status to FAILED, and persist to database

### Requirement: Schedule job for retry
The system SHALL provide a method to reset a job to PENDING status with updated attempt count and exponential backoff retry time.

#### Scenario: Schedule retry with exponential backoff
- **WHEN** mark_pending_with_retry(job_id) is called
- **THEN** increment attempts, set retry_after to now + 2^attempts seconds, update status to PENDING, and persist to database
