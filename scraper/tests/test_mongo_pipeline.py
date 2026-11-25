import pytest
from pymongo import MongoClient
from testcontainers.mongodb import MongoDbContainer

from scraper.scraper.items import ScrapedPdfItem
from scraper.scraper.pipelines import MongoPipeline


@pytest.fixture
def mongo_url():
    with MongoDbContainer("mongodb/mongodb-atlas-local:latest") as mongo:
        host = mongo.get_container_host_ip()
        port = mongo.get_exposed_port(27017)
        yield f"mongodb://{host}:{port}/test_fiachat?directConnection=true"


@pytest.mark.skip(reason="unsure if there'll be value")
def test_process_item_with_scraped_pdf_writes_info_and_job_atomically(mongo_url):
    # Arrange
    scraped_pdf_item = ScrapedPdfItem()
    scraped_pdf_item["url"] = "url"
    scraped_pdf_item["title"] = "title"
    scraped_pdf_item["publish_date"] = "1234"

    pipeline = MongoPipeline(mongo_url)
    pipeline.open_spider(None)

    # Act
    pipeline.process_item(scraped_pdf_item, None)

    # Assert
    client = MongoClient(mongo_url)
    pdf_info_collection = client["test_fiachat"]["pdf_info"]
    job_collection = client["test_fiachat"]["jobs"]

    pdf_info = pdf_info_collection.find_one(
        {
            "url": scraped_pdf_item["url"],
            "title": scraped_pdf_item["title"],
            "publish_date": scraped_pdf_item["publish_date"],
        }
    )
    assert pdf_info is not None
    assert job_collection.find_one({"document_id": pdf_info["_id"]}) is not None
