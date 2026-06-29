import sys
import os
import argparse
from dotenv import load_dotenv

load_dotenv()

# Ensure the scraper package is importable when this script is run directly
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
os.environ.setdefault("SCRAPY_SETTINGS_MODULE", "scraper.settings")


def cmd_run() -> None:
    """Scrape FIA website once, write results to MongoDB, and exit."""
    from scrapy.crawler import CrawlerProcess
    from scrapy.utils.project import get_project_settings

    mongo_uri = os.environ.get("MONGO_URI")
    if not mongo_uri:
        print("Error: MONGO_URI environment variable is required", file=sys.stderr)
        sys.exit(1)

    print("Starting FIA document scraper...")

    try:
        settings = get_project_settings()
        settings.set("MONGO_URI", mongo_uri)

        process = CrawlerProcess(settings)
        process.crawl("documents")
        process.start()

        print("Scraping complete")
        sys.exit(0)
    except Exception as e:
        print(f"Scraper error: {e}", file=sys.stderr)
        sys.exit(1)


def main() -> None:
    """Parse CLI arguments and dispatch to subcommands."""
    parser = argparse.ArgumentParser(description="FIA document scraper CLI")
    subparsers = parser.add_subparsers(dest="command")
    subparsers.add_parser("run", help="Scrape FIA website and write results to MongoDB")

    args = parser.parse_args()

    if args.command == "run":
        cmd_run()
    else:
        parser.print_help()
        sys.exit(1)


if __name__ == "__main__":
    main()
