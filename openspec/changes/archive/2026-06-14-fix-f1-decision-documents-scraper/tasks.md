## 1. Fix Event ID Extraction Bug

- [x] 1.1 Correct the syntax error on line 33 of documents_spider.py: change `e.split("nojs/"[1])` to `e.split("nojs/")[1]`
- [x] 1.2 Verify the fix extracts event IDs correctly (e.g., "60302" from "/decision-document-list/nojs/60302")
- [x] 1.3 Test that AJAX requests are now formed correctly and don't receive 500 errors

## 2. Enable Multi-Year Scraping

- [x] 2.1 Uncomment all years in start_urls (2015, 2019, 2020, 2021, 2022, 2023, 2024, 2025, 2026)
- [x] 2.2 Verify all FIA URLs are still accessible and return valid pages
- [x] 2.3 Test that the scraper can process multiple seasons sequentially without errors

## 3. Add Data Validation and Filtering

- [x] 3.1 Add PDF URL validation: skip documents where the link does not contain ".pdf"
- [x] 3.2 Add published time validation: skip documents where published time is empty or malformed
- [x] 3.3 Implement logging for skipped documents (reason, link, event/season context)
- [x] 3.4 Ensure logging is structured and human-readable for debugging

## 4. Format Output for Data Collection

- [x] 4.1 Store document data as tuples (link, publish_time) in the spider's collection
- [x] 4.2 Ensure documents are collected in the spider's in-memory collection (`links_and_published_times`)
- [x] 4.3 Verify no network calls are made from the scraper after data collection
- [x] 4.4 All collected data is accessible for downstream processing

## 5. Test and Validate

- [x] 5.1 Run scraper on 2026 season only and verify output format is correct
- [x] 5.2 Verify extracted PDF links are valid (absolute URLs ending in .pdf)
- [x] 5.3 Verify extracted published times parse correctly to the expected format
- [x] 5.4 Verify that collected items are present in `links_and_published_times` and contain valid Link and PublishTime entries (no network calls)
- [x] 5.5 Run full multi-year scrape and verify documents from all seasons are collected
- [x] 5.6 Review logs for any skipped or failed documents and confirm counts are reasonable

## 6. Code Quality and Documentation

- [x] 6.1 Review code for clarity and maintainability
- [x] 6.2 Add comments explaining the AJAX request flow and data validation logic
- [x] 6.3 Ensure all magic strings (e.g., CSS selectors, URL patterns) have clear intent
- [x] 6.4 Refactored spider into separate classes following Single Responsibility Principle
