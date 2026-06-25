import scrapy


class ScrapedPdfItem(scrapy.Item):
    """Represents a scraped PDF document from the FIA website."""
    url = scrapy.Field()
    title = scrapy.Field()
    publish_date = scrapy.Field()
