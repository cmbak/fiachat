## ADDED Requirements

### Requirement: Repository accepts database connection

The repository SHALL accept a MongoDB database connection (initialized Beanie database) as a constructor parameter.

#### Scenario: Repository initialized with database
- **WHEN** `PdfInfoRepository(db)` is instantiated with a Beanie-initialized database
- **THEN** the repository stores the connection and is ready for CRUD operations

### Requirement: Get PdfInfo by ID

The repository SHALL retrieve a single PdfInfo document by its MongoDB ID.

#### Scenario: Retrieve existing PDF info
- **WHEN** `get(pdf_info_id)` is called with a valid PdfInfo ID
- **THEN** the PdfInfo document is returned

#### Scenario: Retrieve non-existent PDF info
- **WHEN** `get(pdf_info_id)` is called with an ID that doesn't exist
- **THEN** `None` is returned

### Requirement: Find PdfInfo documents matching filters

The repository SHALL find all PdfInfo documents matching Beanie query filters.

#### Scenario: Find PDF info with status filter
- **WHEN** `find({"status": "indexed"})` is called
- **THEN** all PdfInfo documents with status "indexed" are returned as a list

#### Scenario: Find PDF info with multiple filters
- **WHEN** `find({"status": "pending_indexing", "publish_date": {"$gte": start_date}})` is called
- **THEN** all matching PdfInfo documents are returned

#### Scenario: Find with no matches
- **WHEN** `find({"status": "nonexistent_status"})` is called
- **THEN** an empty list is returned

### Requirement: Update PdfInfo document

The repository SHALL update a PdfInfo document by ID, modifying specified fields and persisting to MongoDB.

#### Scenario: Update PDF info status
- **WHEN** `update(pdf_info_id, {"status": "indexed"})` is called
- **THEN** the PdfInfo document's status field is updated and saved to MongoDB

#### Scenario: Update multiple fields
- **WHEN** `update(pdf_info_id, {"status": "indexed", "title": "New Title"})` is called
- **THEN** both fields are updated and saved

#### Scenario: Update non-existent PDF info
- **WHEN** `update(nonexistent_id, {"status": "indexed"})` is called
- **THEN** a DocumentNotFound exception is raised

### Requirement: Create new PdfInfo document

The repository SHALL create and persist a new PdfInfo document in MongoDB.

#### Scenario: Create PDF info with all fields
- **WHEN** `create({"url": "https://example.com/doc.pdf", "title": "Doc", "publish_date": "2026-01-01", "status": "pending_indexing"})` is called
- **THEN** a new PdfInfo document is created, persisted, and returned
