from datetime import datetime, timedelta
from beanie.exceptions import DocumentNotFound
from models.job_status import JobStatus
from models.pdf_info_status import PdfInfoStatus


class IngestionService:
    """Orchestrates PDF ingestion workflow using repositories."""

    def __init__(self, job_repo, pdf_repo) -> None:
        """Initialize service with job and PDF info repositories."""
        self.job_repo = job_repo
        self.pdf_repo = pdf_repo

    async def poll_and_process(self, ingester) -> None:
        """Poll for eligible pending jobs and process each one."""
        filters = {
            "status": JobStatus.PENDING,
            "retry_after": {"$lte": datetime.utcnow()}
        }
        jobs = await self.job_repo.find(filters)

        for job in jobs:
            await self._process_job(job, ingester)

    async def _process_job(self, job, ingester) -> None:
        """Process a single job: fetch PDF info, ingest, and update status."""
        try:
            await self.job_repo.update(job.id, {"status": JobStatus.PROCESSING})

            pdf_info = await self.pdf_repo.get(job.document_id)

            if pdf_info is None:
                raise DocumentNotFound(f"PDF Info with id {job.document_id} not found")

            await ingester.ingest(pdf_info)

            await self.job_repo.update(job.id, {"status": JobStatus.COMPLETED})
            await self.pdf_repo.update(pdf_info.id, {"status": PdfInfoStatus.INDEXED})
        except Exception:
            await self._handle_failure(job)

    async def _handle_failure(self, job) -> None:
        """Update job status and retry time on failure with exponential backoff."""
        job.attempts += 1
        if job.attempts >= 3:
            await self.job_repo.update(job.id, {"status": JobStatus.FAILED, "attempts": job.attempts})
        else:
            retry_after = datetime.utcnow() + timedelta(seconds=2 ** job.attempts)
            await self.job_repo.update(job.id, {
                "status": JobStatus.PENDING,
                "attempts": job.attempts,
                "retry_after": retry_after
            })
