from datetime import datetime
from typing import Optional


class PublishedTimeExtractor:
    """Handles extraction of published timestamps from document elements."""

    DATE_FORMAT = "%d.%m.%y %H:%M"

    @staticmethod
    def extract_published_time(document_element) -> Optional[str]:
        """Extract published time from the date-display-single span and return as ISO 8601 string."""
        pub_text = document_element.xpath('.//span[@class="date-display-single"]/text()').get()
        if not pub_text:
            return None
        try:
            return datetime.strptime(pub_text.strip(), PublishedTimeExtractor.DATE_FORMAT).isoformat()
        except ValueError:
            return None
