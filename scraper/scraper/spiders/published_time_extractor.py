from typing import Optional


class PublishedTimeExtractor:
    """Handles extraction of published timestamps from document elements."""

    @staticmethod
    def extract_published_time(document_element) -> Optional[str]:
        """Extract published time from document row element, trying multiple patterns."""
        pub_text = PublishedTimeExtractor._try_published_class_pattern(document_element)
        
        if not pub_text:
            pub_text = PublishedTimeExtractor._try_time_element_pattern(document_element)
        
        if not pub_text:
            pub_text = PublishedTimeExtractor._try_text_scan_pattern(document_element)
        
        return (pub_text or "").strip() if pub_text else None

    @staticmethod
    def _try_published_class_pattern(element) -> Optional[str]:
        """Try to extract from elements with 'published' class."""
        pub_text = element.xpath('.//div[@class="published"]//div[@class="field-item"]/text()').get()
        if pub_text:
            return pub_text
        
        pub_text = element.xpath('.//span[@class="published"]/text()').get()
        return pub_text

    @staticmethod
    def _try_time_element_pattern(element) -> Optional[str]:
        """Try to extract from HTML5 time element."""
        return element.xpath('.//time/text()').get()

    @staticmethod
    def _try_text_scan_pattern(element) -> Optional[str]:
        """Scan all text nodes for date-like content."""
        all_text = element.xpath('.//text()').getall()
        for text in all_text:
            text = text.strip()
            if len(text) > 10 and any(c.isdigit() for c in text):
                return text
        return None
