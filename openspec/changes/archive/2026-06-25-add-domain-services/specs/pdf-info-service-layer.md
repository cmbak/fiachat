# PdfInfo Service Layer

## ADDED Requirements

### Requirement: Get PDF info by ID
The system SHALL provide a method to retrieve a PdfInfo document by its ID.

#### Scenario: Return PDF info when document exists
- **WHEN** get_by_id(pdf_id) is called with valid ID
- **THEN** return the PdfInfo document

#### Scenario: Return None when document does not exist
- **WHEN** get_by_id(pdf_id) is called with non-existent ID
- **THEN** return None

### Requirement: Mark PDF as indexed
The system SHALL provide a method to update a PdfInfo document's status to INDEXED.

#### Scenario: Mark single PDF as indexed
- **WHEN** mark_indexed(pdf_id) is called
- **THEN** update the PdfInfo's status field to INDEXED and persist to database
