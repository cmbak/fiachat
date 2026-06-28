## ADDED Requirements

### Requirement: Repository accepts database connection

The repository SHALL accept a MongoDB database connection (initialized Beanie database) as a constructor parameter.

#### Scenario: Repository initialized with database
- **WHEN** `JobRepository(db)` is instantiated with a Beanie-initialized database
- **THEN** the repository stores the connection and is ready for CRUD operations

### Requirement: Get Job by ID

The repository SHALL retrieve a single Job document by its MongoDB ID.

#### Scenario: Retrieve existing job
- **WHEN** `get(job_id)` is called with a valid Job ID
- **THEN** the Job document is returned

#### Scenario: Retrieve non-existent job
- **WHEN** `get(job_id)` is called with an ID that doesn't exist
- **THEN** `None` is returned

### Requirement: Find Jobs matching filters

The repository SHALL find all Job documents matching Beanie query filters.

#### Scenario: Find jobs with status filter
- **WHEN** `find({"status": "pending"})` is called
- **THEN** all Job documents with status "pending" are returned as a list

#### Scenario: Find jobs with multiple filters
- **WHEN** `find({"status": "pending", "retry_after": {"$lte": now}})` is called
- **THEN** all matching Job documents are returned

#### Scenario: Find with no matches
- **WHEN** `find({"status": "nonexistent_status"})` is called
- **THEN** an empty list is returned

### Requirement: Update Job document

The repository SHALL update a Job document by ID, modifying specified fields and persisting to MongoDB.

#### Scenario: Update job status
- **WHEN** `update(job_id, {"status": "completed"})` is called
- **THEN** the Job document's status field is updated and saved to MongoDB

#### Scenario: Update multiple fields
- **WHEN** `update(job_id, {"status": "pending", "retry_after": future_time})` is called
- **THEN** both fields are updated and saved

#### Scenario: Update non-existent job
- **WHEN** `update(nonexistent_id, {"status": "completed"})` is called
- **THEN** a DocumentNotFound exception is raised

### Requirement: Create new Job document

The repository SHALL create and persist a new Job document in MongoDB.

#### Scenario: Create job with all fields
- **WHEN** `create({"document_id": "doc1", "status": "pending", "attempts": 0, "retry_after": epoch})` is called
- **THEN** a new Job document is created, persisted, and returned
