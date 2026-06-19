# decision-documents-collection Specification

## Purpose
TBD - created by archiving change fix-f1-decision-documents-scraper. Update Purpose after archive.
## Requirements
### Requirement: Scraper retrieves decision document links from FIA website
The scraper SHALL extract PDF links for all decision document types from the FIA website's decision-document-list AJAX endpoint across specified championship seasons.

#### Scenario: Extract links from a single event
- **WHEN** the scraper receives an HTML response from `/decision-document-list/ajax/{eventId}`
- **THEN** it SHALL extract all PDF links that contain "decision_" in the href attribute
- **AND** the links SHALL be absolute URLs to valid PDF files (contain `.pdf` extension)

#### Scenario: Extract links from multiple events in a season
- **WHEN** the scraper processes a championship season page
- **THEN** it SHALL extract event IDs from the event wrapper list
- **AND** for each event ID, it SHALL POST to `/decision-document-list/ajax/{eventId}` and extract links
- **AND** links from all events SHALL be collected into a single set

### Requirement: Scraper retrieves published timestamps for decision documents
The scraper SHALL extract the published date and time for each decision document in the format required by the API.

#### Scenario: Extract published time from document metadata
- **WHEN** the scraper extracts a PDF link for a decision document
- **THEN** it SHALL also extract the published time from the `div.published div.field-item` element
- **AND** the published time SHALL be in the format `dd.MM.yy HH:mm`
- **AND** the timezone SHALL be labeled as "CET"

#### Scenario: Skip documents with missing published time
- **WHEN** a document link is found but no published time is available
- **THEN** the scraper SHALL skip this document
- **AND** it SHALL log the skipped link with the reason "missing published time"

### Requirement: Scraper validates PDF URLs before including them in output
The scraper SHALL perform basic validation on PDF URLs to avoid including malformed or non-PDF resources in its collected output.

#### Scenario: Validate PDF file extension
- **WHEN** the scraper extracts a link from the decision document list
- **THEN** it SHALL check that the URL contains a `.pdf` extension
- **IF** the URL does not contain `.pdf`, **THEN** the scraper SHALL skip this document and log it

#### Scenario: Collect only valid links
- **WHEN** the scraper processes all documents from an event
- **THEN** only links that pass validation (have `.pdf` extension and published time) SHALL be included in the results

### Requirement: Scraper formats output as PublishedDocument objects
The scraper SHALL format extracted data into `PublishedDocument` records matching the API's expected contract.

#### Scenario: Create PublishedDocument for each valid link
- **WHEN** the scraper has extracted and validated a link, published time, and timezone
- **THEN** it SHALL create a `PublishedDocument` object with properties:
  - `Link`: the PDF URL
  - `PublishTime`: the published time in `dd.MM.yy HH:mm` format
  - `PublishTimeZone`: the string `"CET"`

#### Scenario: Batch and expose collected documents for downstream ingestion
- **WHEN** all documents for a season or batch have been extracted and formatted
- **THEN** the scraper SHALL expose them in the spider's in-memory collection (`links_and_published_times`) as `PublishedDocument`-shaped objects
- **AND** the scraper SHALL NOT make network requests to internal ingestion APIs; a separate ingestion service is expected to consume this collection.

### Requirement: Scraper handles multiple championship seasons
The scraper SHALL support scraping decision documents from all specified F1 championship seasons in a single run.

#### Scenario: Process multiple seasons
- **WHEN** the scraper is configured with URLs for seasons 2015, 2019, 2020, 2021, 2022, 2023, 2024, 2025, 2026
- **THEN** it SHALL process each season URL sequentially
- **AND** it SHALL extract and collect documents from all events across all seasons
- **AND** all collected documents SHALL be formatted and exposed in-memory for downstream ingestion

#### Scenario: Maintain data consistency across seasons
- **WHEN** processing multiple seasons
- **THEN** each document's published time and timezone SHALL be preserved exactly as extracted from the FIA website
- **AND** no data SHALL be merged or deduplicated at the scraper level

### Requirement: Scraper logs skipped and failed documents
The scraper SHALL provide visibility into documents that were skipped or failed validation.

#### Scenario: Log skipped documents
- **WHEN** a document is skipped due to invalid URL or missing published time
- **THEN** the scraper SHALL log the document link, the reason for skipping, and the event/season context
- **AND** logs SHALL be human-readable for debugging purposes

#### Scenario: Log network errors
- **WHEN** a request to the FIA website fails (e.g., 500 error, timeout)
- **THEN** the scraper SHALL log the error, the URL attempted, and the event ID
- **AND** the scraper SHALL continue processing other events rather than failing entirely

