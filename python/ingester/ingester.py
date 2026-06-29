import asyncio
import logging
import sys
from dotenv import load_dotenv

load_dotenv()
from datetime import datetime
from typing import NamedTuple
from pymongo import AsyncMongoClient
from pymongo.errors import ConnectionFailure
from beanie import init_beanie  # type: ignore
from models.job import Job
from models.pdf_info import PdfInfo
import httpx
import io
import pymupdf
import pymupdf4llm
from langchain_text_splitters import MarkdownTextSplitter
from config import Config
from gemini_client import GeminiClient
from repositories.job_repository import JobRepository
from repositories.pdf_info_repository import PdfInfoRepository
from services.ingestion_service import IngestionService
from services.job_service import JobService
from services.pdf_info_service import PdfInfoService

logging.basicConfig(
    level=logging.INFO,
    format="%(asctime)s %(levelname)s %(message)s",
    stream=sys.stdout,
)
logger = logging.getLogger(__name__)


class ScrapedPdfInfo(NamedTuple):
    url: str
    publish_date: str


class Ingester:
    def __init__(self, gemini_client: GeminiClient, vector_collection_name: str, db):
        self._gemini_client = gemini_client
        self._vector_collection_name = vector_collection_name
        self._db = db

    async def ingest(self, pdf_info: ScrapedPdfInfo):
        """Download, chunk, and embed PDF content."""
        pdf_chunks = await self._get_pdf_chunks_from_url(pdf_info.url)

        embeddings = await self._generate_embeddings(pdf_chunks)
        await self._store_chunks(pdf_chunks, embeddings, pdf_info.publish_date)

    async def _get_pdf_chunks_from_url(self, url: str):
        """Download PDF from URL and split into markdown chunks."""
        async with httpx.AsyncClient() as client:
            response = await client.get(url)
            response.raise_for_status()
            pdf_bytes = io.BytesIO(response.content)

            pdf = pymupdf.open(stream=pdf_bytes, filetype="pdf")
            markdown_text = pymupdf4llm.to_markdown(pdf)

            splitter = MarkdownTextSplitter(chunk_size=1000, chunk_overlap=200)

            return splitter.split_text(markdown_text)

    async def _generate_embeddings(self, chunks: list[str]) -> list[list[float]]:
        """Generate embeddings for text chunks using Gemini."""
        return self._gemini_client.embed_chunks(chunks)

    async def _store_chunks(
        self, chunks: list[str], embeddings: list[list[float]], publish_time: str
    ):
        """Store text chunks with embeddings in the vector collection."""
        publish_dt = datetime.fromisoformat(publish_time)

        docs = [
            {"text": chunk, "embedding": embedding, "publishTime": publish_dt}
            for chunk, embedding in zip(chunks, embeddings)
        ]

        await self._db[self._vector_collection_name].insert_many(docs)


async def main() -> None:
    """Initialize connection, poll for pending jobs once, and exit."""
    mongodb_connection_string = Config.get_mongodb_connection_string()
    mongodb_database_name = Config.get_mongodb_database_name()
    mongodb_vector_collection_name = Config.get_mongodb_vector_collection_name()
    gemini_api_key = Config.get_gemini_api_key()

    logger.info("Starting ingester...")

    try:
        client = AsyncMongoClient(mongodb_connection_string)
        db = client[mongodb_database_name]

        await init_beanie(database=db, document_models=[Job, PdfInfo])
    except ConnectionFailure as e:
        logger.error(f"MongoDB connection failed: {e}")
        sys.exit(1)

    job_repo = JobRepository(db)
    pdf_repo = PdfInfoRepository(db)

    job_service = JobService(job_repo)
    pdf_info_service = PdfInfoService(pdf_repo)

    gemini_client = GeminiClient(gemini_api_key)
    ingester = Ingester(gemini_client, mongodb_vector_collection_name, db)

    service = IngestionService(job_service, pdf_info_service)
    completed, failed = await service.poll_and_process(ingester)

    logger.info(f"Processed {completed + failed} jobs: {completed} completed, {failed} failed")
    sys.exit(0)


if __name__ == "__main__":
    asyncio.run(main())
