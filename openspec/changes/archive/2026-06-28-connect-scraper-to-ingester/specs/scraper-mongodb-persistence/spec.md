## ADDED Requirements

### Requirement: Scraper SHALL write scraped documents atomically to MongoDB

The scraper SHALL write a `PdfInfo` record and a corresponding `Job` record in a single MongoDB transaction. Both records SHALL be created together or both rolled back together (all-or-nothing semantics). No partial state (orphaned documents) is acceptable.

#### Scenario: Successful atomic write
- **WHEN** scraper finds a new document and calls the MongoDB pipeline
- **THEN** both `PdfInfo` and `Job` records are written to MongoDB in the same transaction
- **AND** the `Job` record has status `PENDING`
- **AND** the `Job` record has a `document_id` field referencing the `PdfInfo` record's ID

#### Scenario: Transaction rollback on failure
- **WHEN** an error occurs after `PdfInfo` is written but before `Job` is written (e.g., database connection lost)
- **THEN** the entire transaction rolls back
- **AND** neither `PdfInfo` nor `Job` records exist in the database
- **AND** no partial state is left behind

### Requirement: MongoDB pipeline SHALL accept injected connection URI

The scraper's MongoDB pipeline SHALL accept a MongoDB connection URI via constructor parameter (not hardcoded), enabling tests to inject a test database.

#### Scenario: Pipeline initialized with test URI
- **WHEN** the MongoDB pipeline is instantiated with `MONGO_URI=mongodb://localhost:27017/test_db`
- **THEN** it connects to the specified MongoDB instance
- **AND** reads and writes go to that instance

#### Scenario: Pipeline reads URI from Scrapy settings
- **WHEN** the Scrapy crawler loads the pipeline via `from_crawler()`
- **THEN** it retrieves `MONGO_URI` from `crawler.settings.get('MONGO_URI')`
- **AND** uses that URI to initialize the connection

### Requirement: Scraper SHALL create PdfInfo with correct schema

The scraper SHALL write `PdfInfo` records with the following fields:
- `url` (string): The document URL
- `title` (string): Document title from the FIA website
- `publish_date` (string): ISO format publish date (e.g., "2026-06-25")
- `status` (string): Initial status SHALL be `PENDING_INDEXING`

#### Scenario: PdfInfo record structure
- **WHEN** scraper writes a scraped document
- **THEN** the `PdfInfo` record in MongoDB contains all required fields
- **AND** `publish_date` is in ISO format
- **AND** `status` is `PENDING_INDEXING`

### Requirement: Scraper SHALL create Job with correct schema

The scraper SHALL write `Job` records with the following fields:
- `document_id` (ObjectId): Reference to the `PdfInfo` record's `_id`
- `status` (string): Initial status SHALL be `PENDING`
- `attempts` (int): Initial attempt count SHALL be 0

#### Scenario: Job record structure
- **WHEN** scraper writes a job for a newly scraped document
- **THEN** the `Job` record in MongoDB contains all required fields
- **AND** `document_id` matches the `_id` of the corresponding `PdfInfo` record
- **AND** `status` is `PENDING`
- **AND** `attempts` is 0
