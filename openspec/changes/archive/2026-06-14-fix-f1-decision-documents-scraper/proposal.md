## Why

The F1 decision documents scraper is completely broken and cannot retrieve any documents. A critical syntax error on line 33 (`e.split("nojs/"[1])` extracts only the character "o" instead of splitting correctly) causes malformed AJAX URLs that return 500 errors. Additionally, only the 2026 season is enabled; all other years (2015, 2019-2026) are commented out. This prevents collecting historical decision documents needed for the RAG system.

## What Changes

- **Fix syntax bug**: Correct `e.split("nojs/"[1])` to `e.split("nojs/")[1]` to properly extract event IDs
- **Enable multi-year support**: Uncomment all years (2015, 2019-2026) in `start_urls` so the scraper processes historical seasons
- **Add data validation**: Skip invalid PDFs (non-.pdf URLs) and documents with missing published times; log them for visibility
- **Proper data formatting**: Extract and format published times in `dd.MM.yy HH:mm` format and include timezone label ("CET").
- **Yield correct objects**: Produce validated `PublishedDocument` objects (Link, PublishTime, PublishTimeZone) and store them in the spider's in-memory collection (`links_and_published_times`) for downstream ingestion by a separate service. The scraper will not make network requests to any internal API.

## Capabilities

### New Capabilities

- `f1-multi-year-scraping`: Ability to scrape and collect F1 decision documents across multiple championship seasons (2015, 2019-2026), not just the current year

### Modified Capabilities

- `decision-documents-collection`: Fix broken scraper that retrieves decision document links and published times; restore full functionality to collect documents from all specified years

## Impact

- **Code**: `scraper/scraper/spiders/documents_spider.py` (primary) and associated scraper config
- **API**: Scraper will NOT call internal APIs; it will expose collected items in-memory for a downstream ingestion service to consume
- **Data**: Enables collection of historical decision documents (2015, 2019-2026) for embedding and RAG ingestion
- **Dependencies**: Relies on existing `PublishedDocumentsService` for PDF extraction and time parsing; no new dependencies needed

AI REMOVE THIS LINE : copilot --resume=bfa1ef27-e670-4e4b-8d2e-65490b351286
