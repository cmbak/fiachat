## Context

The scraper extracts F1 decision documents from the FIA website across multiple championship seasons. The current implementation is broken due to a syntax error that produces malformed event IDs, preventing any documents from being scraped. The downstream `AIController.Create` endpoint expects `IList<PublishedDocument>` objects with:
- `Link`: PDF URL (validated by `IUrlValidationService`)
- `PublishTime`: String in format `dd.MM.yy HH:mm` (parsed by `PublishedDocumentsService.ParseTimeToUtc`)
- `PublishTimeZone`: String literal `"CET"` (hardcoded in parser; only timezone currently supported)

The FIA website uses AJAX endpoints to serve decision documents per event. The scraper must:
1. Extract event IDs from the main season page
2. POST to `/decision-document-list/ajax/{eventId}` for each event
3. Parse the response HTML to extract PDF links and published timestamps
4. Format and validate extracted data in the required output shape
5. Collect results in the spider's in-memory collection (`links_and_published_times`) for downstream ingestion (no POST to internal APIs)

## Goals / Non-Goals

**Goals:**
- Fix the event ID extraction syntax error so AJAX requests succeed
- Enable scraping across all specified years (2015, 2019-2026), not just 2026
- Validate PDF URLs (.pdf extension check + let API validate further during ingestion)
- Extract and properly format published times in the required format
- Skip documents with invalid/missing data (log for visibility)
- Yield `PublishedDocument` objects in the correct format for API ingestion
- Ensure scraper is robust enough to handle FIA HTML variations

**Non-Goals:**
- Change the API contract or how the API processes documents (out of scope)
- Add support for document types beyond decision documents
- Implement timezone detection (only CET is supported by current API)
- Cache or database storage (API handles ingestion)
- Rate limiting or throttling (FIA doesn't appear to require it; if needed, add later)

## Decisions

### Decision 1: Fix Event ID Extraction Bug
**Technical Choice**: Change line 33 from `[e.split("nojs/"[1]) for e in events]` to `[e.split("nojs/")[1] for e in events]`

**Rationale**: The current code evaluates `"nojs/"[1]` as a string index operation (returns "o"), not a split result. Fixing this to index the split result correctly extracts event IDs like "60302".

**Alternatives Considered**:
- Use regex to extract: `re.search(r'nojs/(\d+)', e).group(1)` — More explicit but overkill
- Parse URL with urllib: More robust but adds overhead — Not necessary for stable FIA URLs

### Decision 2: Multi-Year Scraping Strategy
**Technical Choice**: Uncomment all years in `start_urls` and let Scrapy iterate through them naturally. No parametrization.

**Rationale**: All URLs are stable and known. Keeping them in config is simpler than introducing URL generation logic. If new years need to be added, a simple edit suffices.

**Alternatives Considered**:
- Accept years as command-line args: `scrapy crawl documents -a years=2024,2025` — More flexible but adds complexity
- Generate URLs dynamically from a config file: Defers the problem; still need to maintain the list somewhere

### Decision 3: Data Validation Strategy
**Technical Choice**: Scraper validates PDF URLs (extension check) and published times; skip invalid entries; log them. Let downstream ingestion or manual review validate further.

**Rationale**: Early validation reduces noise sent to the API. Scraper logs allow debugging. API can still fail gracefully on invalid data. Skipping avoids partial failures (where some docs succeed, others fail).

**Alternatives Considered**:
- Reject entire batch if any doc is invalid: Too strict; one bad timestamp ruins the whole scrape
- No validation in scraper, let API handle it: API already has validation; redundant work and error handling
- Store failed docs for retry: Overengineered for a batch scraper

### Decision 4: Published Time Extraction and Formatting
**Technical Choice**: Extract published time from the HTML exactly as it appears (format: `dd.MM.yy HH:mm`), validate format, include timezone label "CET" as required by API.

**Rationale**: The API's `ParseTimeToUtc` method expects this exact format and timezone. FIA timestamps already use this format. No transformation needed.

**Alternatives Considered**:
- Convert to ISO 8601: API doesn't support it; would require changes to `PublishedDocumentsService`
- Auto-detect timezone from document content: Unreliable; API hardcodes CET anyway

### Decision 5: PDF URL Validation
**Technical Choice**: Check `.pdf` extension in the URL; skip non-PDFs. API's `ExtractChunksFromUrlAsync` will fail on actual invalid PDFs during ingestion (caught and logged by API).

**Rationale**: Fast pre-filter catches obvious non-PDFs (e.g., decision documents that link to non-PDF resources). HTTP HEAD checks are too slow per-document. API already validates by attempting download.

**Alternatives Considered**:
- HTTP HEAD request to check Content-Type: Adds 100ms+ per document; for 1000+ docs, significant latency
- Only validate in API: Silently ingests garbage; wastes compute on failed downloads

### Decision 6: XPath Selectors Robustness
**Technical Choice**: Keep existing XPath selectors but review them against current FIA HTML. If selectors fail, log a clear error and skip the event.

**Rationale**: Without testing the HTML, changing selectors speculatively could introduce new bugs. Current selectors are close to correct (issue is event ID extraction, not XPath). If FIA changed their HTML significantly, scraper should fail loudly, not silently.

**Alternatives Considered**:
- Rewrite selectors preemptively: No evidence they're broken; premature optimization
- Test selectors as part of the fix: Good idea; should be in test coverage, not design

## Risks / Trade-offs

**[Risk] Silent data loss if documents are skipped**
→ Mitigation: Log every skipped document with reason (invalid URL, missing time, etc.). User can review logs and investigate.

**[Risk] HTML structure changes on FIA website break scraper**
→ Mitigation: XPath errors will cause exceptions; add structured error logging. Set up monitoring or periodic test scrapes.

**[Risk] Rate limiting or blocking from FIA**
→ Mitigation: Monitor response codes. If 429s or blocks appear, add backoff/throttling. Currently no evidence this is needed.

**[Risk] Batch size to API could be very large (1000+ documents)**
→ Mitigation: API already chunks text; no concern on scraper side. If HTTP timeouts occur, implement request batching in scraper.

**[Trade-off] Skipping invalid docs vs. strict validation**
→ Acceptance: Skipping is pragmatic for a scraper. Strict validation would require retry logic or manual intervention, which doesn't fit the use case.

## Migration Plan

1. Deploy scraper fix (code changes only)
2. Run test scrape on 2026 season only; verify output format and API ingestion
3. Uncomment other years; run full multi-year scrape
4. Review logs for skipped documents and any errors
5. Monitor API processing of documents (embedding, chunking)

Rollback: Revert code; existing data remains in database.

## Open Questions

- Have the FIA website's HTML/XPath selectors changed recently? Recommend manual testing of selectors before/after deployment.
- What is the expected volume of documents per season? If very large, should we batch submissions to the API?
- Should there be a "dry run" mode that logs what would be scraped without sending to API?
