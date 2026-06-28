from typing import List, Optional


class DocumentLinkExtractor:
    """Handles extraction and validation of document links."""

    DOCUMENT_TYPES = ["infringement", "decision_", "offence_", "protest"]
    PDF_EXTENSION = '.pdf'

    @staticmethod
    def extract_documents_by_type(docs_elements, doc_type: str) -> List:
        """Find all document rows containing the specified document type."""
        matching_docs = []
        for li in docs_elements:
            if li.xpath(f'.//a[contains(@href, "{doc_type}")]').get():
                matching_docs.append(li)
        return matching_docs

    @staticmethod
    def extract_link_from_document(document_element, doc_type: str) -> Optional[str]:
        """Extract href from document element matching the doc type."""
        return document_element.xpath(f'.//a[contains(@href, "{doc_type}")]/@href').get()

    @staticmethod
    def is_valid_pdf_url(url: str) -> bool:
        """Validate that URL points to a PDF file."""
        return url.lower().endswith(DocumentLinkExtractor.PDF_EXTENSION)

    @staticmethod
    def extract_title_from_document(document_element, doc_type: str) -> str:
        """Extract title from document element link text."""
        title = document_element.xpath(f'.//a[contains(@href, "{doc_type}")]/text()').get()
        return (title or "").strip()

    @staticmethod
    def is_complete_document_data(url: str, pub_text: Optional[str]) -> bool:
        """Validate that document has both URL and publication time."""
        return bool(url) and bool(pub_text)
