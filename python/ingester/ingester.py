import os
import asyncio
from datetime import datetime, timedelta
from pymongo import AsyncMongoClient
from beanie import init_beanie  # type: ignore
from beanie.exceptions import DocumentNotFound
from models.job import Job
from models.job_status import JobStatus
from models.pdf_info import PdfInfo
from models.pdf_info_status import PdfInfoStatus
import httpx
import io
import pymupdf
import pymupdf4llm
from langchain_text_splitters import MarkdownTextSplitter
from config import Config
from gemini_client import GeminiClient

MONGODB_CONNECTION_STRING = Config.get_mongodb_connection_string()
MONGODB_DATABASE_NAME = Config.get_mongodb_database_name()
MONGODB_VECTOR_COLLECTION_NAME = Config.get_mongodb_vector_collection_name()
GEMINI_API_KEY = Config.get_gemini_api_key()


class Ingester:
    def __init__(self, gemini_client: GeminiClient, vector_collection_name: str, db):
        self._gemini_client = gemini_client
        self._vector_collection_name = vector_collection_name
        self._db = db

    async def poll_pending_jobs(self):
        """Polls for pending jobs (documents to chunk + store in mongo)"""
        async for job in Job.find(Job.status == JobStatus.PENDING, Job.retry_after <= datetime.utcnow()):
            job.status = JobStatus.PROCESSING
            await job.save()

            pdf_info = await PdfInfo.get(job.document_id)

            if pdf_info is None:
                raise DocumentNotFound(f"PDF Info with id {job.document_id} not found")

            try:
                await self.ingest(pdf_info)
                job.status = JobStatus.COMPLETED
                await job.save()
            except Exception:
                await self._handle_failure(job)

    async def _handle_failure(self, job: Job):
        """Update job status and retry time on failure with exponential backoff."""
        job.attempts += 1
        if job.attempts >= 3:
            job.status = JobStatus.FAILED
        else:
            job.retry_after = datetime.utcnow() + timedelta(seconds=2 ** job.attempts)
            job.status = JobStatus.PENDING
        await job.save()

    async def ingest(self, pdf_info: PdfInfo):
        """Download, chunk, and embed PDF content"""
        pdf_chunks = await self._get_pdf_chunks_from_url(pdf_info.url)

        embeddings = await self._generate_embeddings(pdf_chunks)
        await self._store_chunks(pdf_chunks, embeddings, pdf_info.publish_date)

        pdf_info.status = PdfInfoStatus.INDEXED
        await pdf_info.save()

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

    async def _store_chunks(self, chunks: list[str], embeddings: list[list[float]], publish_time: str):
        publish_dt = datetime.fromisoformat(publish_time)

        docs = [
            {"text": chunk, "embedding": embedding, "publishTime": publish_dt}
            for chunk, embedding in zip(chunks, embeddings)
        ]

        await self._db[self._vector_collection_name].insert_many(docs)


async def main():
    """Initialize connection and start polling for jobs"""
    client = AsyncMongoClient(MONGODB_CONNECTION_STRING)
    db = client[MONGODB_DATABASE_NAME]

    await init_beanie(database=db, document_models=[Job, PdfInfo])

    gemini_client = GeminiClient(GEMINI_API_KEY)
    ingester = Ingester(gemini_client, MONGODB_VECTOR_COLLECTION_NAME, db)
    await ingester.poll_pending_jobs()


if __name__ == "__main__":
    asyncio.run(main())
