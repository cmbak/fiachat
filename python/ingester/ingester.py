from pymongo import AsyncMongoClient
from beanie import init_beanie  # type: ignore
from beanie.exceptions import DocumentNotFound
from models.job import Job
from models.job_status import JobStatus
from models.pdf_info import PdfInfo
import httpx
import io
import pymupdf
import pymupdf4llm
from langchain_text_splitters import MarkdownTextSplitter


class Ingester:
    # TODO failed jobs?

    async def poll_pending_jobs(self):  # TODO why async
        """Polls for pending jobs (documents to chunk + store in mongo)"""
        client = AsyncMongoClient("string here")  # pyright: ignore[reportUnknownVariableType]

        await init_beanie(database=client.name, document_models=[Job, PdfInfo])

        async for job in Job.find(Job.status == JobStatus.PENDING):
            job.status = JobStatus.PROCESSING
            await job.save()

            pdf_info = await PdfInfo.get(job.document_id)

            if pdf_info is None:
                raise DocumentNotFound(f"PDF Info with id {job.document_id} not found")

            await self.ingest(pdf_info)

    async def ingest(self, pdf_info: PdfInfo):
        """chunking"""

        pdf_chunks = await self._get_pdf_chunks_from_url(pdf_info.url)

        # TODO generate embeddings
        # TODO store in mongo

    async def _get_pdf_chunks_from_url(self, url: str):
        async with httpx.AsyncClient() as client:
            response = await client.get(url)
            response.raise_for_status()
            pdf_bytes = io.BytesIO(response.content)

            pdf = pymupdf.open(stream=pdf_bytes, filetype="pdf")
            markdown_text = pymupdf4llm.to_markdown(pdf)

            splitter = MarkdownTextSplitter()

            return splitter.split_text(markdown_text)


asyncio.run(main())
