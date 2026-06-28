import logging
from beanie.exceptions import DocumentNotFound
from services.job_service import JobService
from services.pdf_info_service import PdfInfoService

logger = logging.getLogger(__name__)


class IngestionService:
    """Orchestrates PDF ingestion workflow."""

    def __init__(self, job_service: JobService, pdf_info_service: PdfInfoService) -> None:
        """Initialize with job and PDF info services."""
        self.job_service = job_service
        self.pdf_info_service = pdf_info_service

    async def poll_and_process(self, ingester) -> tuple[int, int]:
        """Poll for eligible pending jobs and process each one. Returns (completed, failed) counts."""
        jobs = await self.job_service.find_eligible_pending_jobs()
        completed = 0
        failed = 0
        for job in jobs:
            success = await self._process_job(job, ingester)
            if success:
                completed += 1
            else:
                failed += 1
        return completed, failed

    async def _process_job(self, job, ingester) -> bool:
        """Process a single job. Returns True on success, False on failure."""
        logger.info(f"Processing job {job.id}")
        try:
            await self.job_service.mark_processing(job.id)

            pdf_info = await self.pdf_info_service.get_by_id(job.document_id)

            if pdf_info is None:
                raise DocumentNotFound(f"PDF Info with id {job.document_id} not found")

            logger.info(f"Processing job {job.id}: {pdf_info.url}")
            await ingester.ingest(pdf_info)

            await self.job_service.mark_completed(job.id)
            await self.pdf_info_service.mark_indexed(pdf_info.id)
            logger.info(f"Job {job.id} completed successfully")
            return True
        except Exception as e:
            logger.error(f"Job {job.id} failed: {e}")
            await self._handle_failure(job)
            return False

    async def _handle_failure(self, job) -> None:
        """Delegate job failure handling to job service based on current attempt count."""
        if job.attempts + 1 >= 3:
            await self.job_service.mark_failed(job.id)
            logger.warning(f"Job {job.id} marked FAILED after {job.attempts + 1} attempts")
        else:
            await self.job_service.mark_pending_with_retry(job.id)
            logger.info(f"Job {job.id} reset to PENDING (attempt {job.attempts + 1}/3)")
