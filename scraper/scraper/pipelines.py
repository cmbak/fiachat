from pymongo import MongoClient
from scraper.items import ScrapedPdfItem


class MongoPipeline:
    """Writes scraped PDF items atomically to MongoDB."""

    def __init__(self, mongo_uri: str) -> None:
        """Initialize with MongoDB connection URI."""
        self.mongo_uri = mongo_uri
        self.client = None
        self.db = None

    @classmethod
    def from_crawler(cls, crawler) -> "MongoPipeline":
        """Create pipeline instance from Scrapy crawler settings."""
        return cls(mongo_uri=crawler.settings.get("MONGO_URI"))

    def open_spider(self, spider) -> None:
        """Open MongoDB connection when spider starts."""
        self.client = MongoClient(self.mongo_uri)
        self.db = self.client.get_default_database()

    def close_spider(self, spider) -> None:
        """Close MongoDB connection when spider closes."""
        if self.client:
            self.client.close()

    def process_item(self, item: ScrapedPdfItem, spider) -> ScrapedPdfItem:
        """Write PdfInfo and Job atomically to MongoDB."""
        self._write_atomically(item)
        return item

    def _write_atomically(self, item: ScrapedPdfItem) -> None:
        """Write PdfInfo and corresponding Job in a single MongoDB transaction."""
        pdf_info_data = {
            "url": item["url"],
            "title": item["title"],
            "publish_date": item["publish_date"],
            "status": "pending_indexing",
        }
        job_data = {
            "status": "pending",
            "attempts": 0,
        }

        with self.client.start_session() as session:
            with session.start_transaction():
                result = self.db["pdf_info"].insert_one(pdf_info_data, session=session)
                job_data["document_id"] = result.inserted_id
                self.db["jobs"].insert_one(job_data, session=session)
