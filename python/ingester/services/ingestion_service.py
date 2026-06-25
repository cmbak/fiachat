from beanie.exceptions import DocumentNotFound
from services.job_service import JobService
from services.pdf_info_service import PdfInfoService


class IngestionService:
    """Orchestrates PDF ingestion workflow."""

    def __init__(self, job_service: JobService, pdf_info_service: PdfInfoService) -> None:
        """Initialize with job and PDF info services."""
        self.job_service = job_service
        self.pdf_info_service = pdf_info_service

    async def poll_and_process(self, ingester) -> None:
        """Poll for eligible pending jobs and process each one."""
        jobs = await self.job_service.find_eligible_pending_jobs()
        for job in jobs:
            await self._process_job(job, ingester)

    async def _process_job(self, job, ingester) -> None:
        """Process a single job: fetch PDF info, ingest, and update status."""
        try:
            await self.job_service.mark_processing(job.id)

            pdf_info = await self.pdf_info_service.get_by_id(job.document_id)

            if pdf_info is None:
                raise DocumentNotFound(f"PDF Info with id {job.document_id} not found")

            await ingester.ingest(pdf_info)

            await self.job_service.mark_completed(job.id)
            await self.pdf_info_service.mark_indexed(pdf_info.id)
        except Exception:
            await self._handle_failure(job)

    async def _handle_failure(self, job) -> None:
        """Delegate job failure handling to job service based on current attempt count."""
        if job.attempts + 1 >= 3:
            await self.job_service.mark_failed(job.id)
        else:
            await self.job_service.mark_pending_with_retry(job.id)
