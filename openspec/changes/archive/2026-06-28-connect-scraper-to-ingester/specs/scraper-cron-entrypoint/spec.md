## ADDED Requirements

### Requirement: Scraper SHALL have a CLI entrypoint for cron execution

The scraper SHALL provide a command-line interface that runs one complete scrape cycle and exits cleanly. The entrypoint SHALL NOT loop or daemonize.

#### Scenario: Scraper runs once and exits
- **WHEN** the scraper is invoked via `python -m scraper.cli run` (or similar CLI command)
- **THEN** it scrapes the FIA website for new documents
- **AND** writes all found documents to MongoDB via the atomic write mechanism
- **AND** exits with status code 0 on success
- **AND** does not remain running or polling

#### Scenario: Scraper handles connection errors gracefully
- **WHEN** the MongoDB connection fails during the write phase
- **THEN** the scraper logs the error to stdout/stderr
- **AND** exits with a non-zero status code
- **AND** does not retry automatically (relies on external cron scheduler for retry)

### Requirement: Scraper CLI SHALL read configuration from environment

The scraper CLI SHALL read configuration (e.g., MongoDB URI, FIA website URL) from environment variables or config files, not hardcoded values.

#### Scenario: Scraper reads MONGO_URI from environment
- **WHEN** the environment variable `MONGO_URI` is set before running the scraper
- **THEN** the scraper connects to that MongoDB instance
- **AND** writes scraped documents to that database

### Requirement: Scraper SHALL log progress and errors

The scraper SHALL log to stdout/stderr (not structured logging) with clear messages indicating:
- When scraping starts and completes
- How many documents were found
- Any errors that occur (connection failures, parsing errors, etc.)

#### Scenario: Scraper logs completion summary
- **WHEN** scraping completes successfully
- **THEN** the scraper outputs a message like "Scraped 42 documents, wrote to MongoDB"
- **AND** logs are human-readable (not JSON)

#### Scenario: Scraper logs errors
- **WHEN** an error occurs (e.g., network timeout, parsing failure)
- **THEN** the scraper logs the error message and stack trace to stderr
- **AND** exits cleanly without partial state
