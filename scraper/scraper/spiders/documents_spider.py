from typing import Generator, List, Optional
from parsel import Selector
import scrapy
from scrapy.http import Response

from scraper.items import ScrapedPdfItem
from .ajax_response_parser import AjaxResponseParser
from .published_time_extractor import PublishedTimeExtractor
from .document_link_extractor import DocumentLinkExtractor


class DocumentsSpider(scrapy.Spider):
    """Responsible for orchestrating the scraping workflow."""

    name = "documents"

    start_urls = [
        "https://www.fia.com/documents/championships/fia-formula-one-world-championship-14/season/season-2026-2072",
        "https://www.fia.com/documents/championships/fia-formula-one-world-championship-14/season/season-2025-2071",
        "https://www.fia.com/documents/championships/fia-formula-one-world-championship-14/season/season-2024-2043",
        "https://www.fia.com/documents/championships/fia-formula-one-world-championship-14/season/season-2023-2042",
        "https://www.fia.com/documents/championships/fia-formula-one-world-championship-14/season/season-2022-2005",
        "https://www.fia.com/documents/championships/fia-formula-one-world-championship-14/season/season-2021-1108",
        "https://www.fia.com/documents/championships/fia-formula-one-world-championship-14/season/season-2020-1059",
        "https://www.fia.com/documents/championships/fia-formula-one-world-championship-14/season/season-2019-971",
        "https://www.fia.com/documents/championships/fia-formula-one-world-championship-14/season/season-2015-249",
    ]

    def parse(self, response: Response) -> Generator:
        """Extract event IDs from the main page and yield requests for each event."""
        event_ids = self._extract_event_ids(response)

        for event_id in event_ids:
            yield self._create_event_request(response, event_id)

    def parse_page(self, response: Response) -> Generator:
        """Parse event document page and yield ScrapedPdfItem for each valid document."""
        selector = self._get_document_selector(response)
        docs = selector.css("ul.document-row-wrapper li.document-row")

        for doc_type in DocumentLinkExtractor.DOCUMENT_TYPES:
            yield from self._extract_documents_of_type(response, docs, doc_type)

    def _extract_event_ids(self, response: Response) -> List[str]:
        """Extract event IDs from event wrapper links."""
        events = response.xpath('//ul[@class="event-wrapper"]/li/a/@href').getall()
        return [e.split("nojs/")[1] for e in events if "nojs/" in e]

    def _create_event_request(self, response: Response, event_id: str) -> scrapy.Request:
        """Create a POST request for fetching event documents."""
        url = response.urljoin(f"/decision-document-list/ajax/{event_id}")
        return scrapy.Request(
            url=url,
            method="POST",
            callback=self.parse_page,
        )

    def _get_document_selector(self, response: Response) -> Selector:
        """Get a selector for document content, handling both AJAX and HTML responses."""
        html_fragment = AjaxResponseParser.extract_html_from_ajax(response.text)

        if html_fragment:
            return Selector(text=html_fragment)

        return response

    def _extract_documents_of_type(
        self, response: Response, docs_elements, doc_type: str
    ) -> Generator:
        """Yield ScrapedPdfItem for each valid document of the given type."""
        matching_docs = DocumentLinkExtractor.extract_documents_by_type(docs_elements, doc_type)

        for doc_element in matching_docs:
            item = self._create_item_from_element(response, doc_element, doc_type)
            if item is not None:
                yield item

    def _create_item_from_element(
        self, response: Response, doc_element, doc_type: str
    ) -> Optional[ScrapedPdfItem]:
        """Build a ScrapedPdfItem from a document element, or return None if invalid."""
        href = DocumentLinkExtractor.extract_link_from_document(doc_element, doc_type)
        if not href:
            return None

        abs_url = response.urljoin(href)

        if not DocumentLinkExtractor.is_valid_pdf_url(abs_url):
            self.logger.info(f"Skipping non-PDF link: {abs_url}")
            return None

        pub_time = PublishedTimeExtractor.extract_published_time(doc_element)

        if not DocumentLinkExtractor.is_complete_document_data(abs_url, pub_time):
            self.logger.info(f"Skipping missing published time for: {abs_url}")
            return None

        title = DocumentLinkExtractor.extract_title_from_document(doc_element, doc_type)

        return ScrapedPdfItem(url=abs_url, title=title, publish_date=pub_time)
