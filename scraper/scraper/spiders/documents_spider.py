import scrapy
from scrapy.http import Response


class DocumentsSpider(scrapy.Spider):
    name = "documents"
    start_urls = [
        "https://www.fia.com/documents/championships/fia-formula-one-world-championship-14/season/season-2025-2071",
        "https://www.fia.com/documents/championships/fia-formula-one-world-championship-14/season/season-2024-2043",
        "https://www.fia.com/documents/championships/fia-formula-one-world-championship-14/season/season-2023-2042",
        "https://www.fia.com/documents/championships/fia-formula-one-world-championship-14/season/season-2022-2005",
        "https://www.fia.com/documents/championships/fia-formula-one-world-championship-14/season/season-2021-1108",
        "https://www.fia.com/documents/championships/fia-formula-one-world-championship-14/season/season-2020-1059",
        "https://www.fia.com/documents/championships/fia-formula-one-world-championship-14/season/season-2019-971",
        "https://www.fia.com/documents/championships/fia-formula-one-world-championship-14/season/season-2015-249"        
    ]
    classes_of_documents = ["infringement", "decision_", "offence_", "protest"]
    links_and_published_times = set()

    def parse(self, response: Response):
        # By default, if at least one grand prix has taken place
        # The documents for that grand prix will already be displayed on the page
        # So need to 'click' on other grand prix uls so spider can scrape all the docs
        # Link to 'click' is .../decision-document-list/nojs/xxxxx
        # When clicked it sends POST request to https://www.fia.com/decision-document-list/ajax/XXXXX

        events = response.xpath('//ul[@class="event-wrapper"]/li/a/@href').getall()
        event_ids = [e.split("nojs/"[1]) for e in events]

        for event_id in event_ids:
            yield scrapy.Request(
                url=response.urljoin(f"/decision-document-list/ajax/{event_id}"),
                method="POST",
                callback=self.parse_page,
            )

        # TODO send to api for chunking/ingestion

    def parse_page(self, response: Response):
        """Gets all the pdfs and published times visible on a page and appends them as tuples to the set of all the pdfs and times"""

        docs = response.css("ul.document-row-wrapper li.document-row")
        anchor_elements = docs.xpath(
            '//div[contains(@class, "node-decision-document")]/a'
        )

        for doc_type in self.classes_of_documents:
            pdf_anchors = anchor_elements.xpath(f'[contains(@href, "{doc_type}")]')

            if len(pdf_anchors) == 0:
                continue

            pdf_links = anchor_elements.xpath(
                f'[contains(@href, "{doc_type}")]/@href'
            ).getall()

            published_times = (
                pdf_anchors.css("div.published div.field-item")
                .xpath("string()")
                .getall()
            )

            # TODO separate date time and time zone

            self.links_and_published_times.update(list(zip(pdf_links, published_times)))
