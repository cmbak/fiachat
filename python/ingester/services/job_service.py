from datetime import UTC, datetime, timedelta

from beanie import PydanticObjectId
from beanie.exceptions import DocumentNotFound
from models.job import Job
from models.job_status import JobStatus
from repositories.job_repository import JobRepository

# TODO eval repo-service pattern
# TODO retries?


class JobService:
    """Domain service for Job operations."""

    def __init__(self, job_repo: JobRepository) -> None:
        """Initialize with a JobRepository."""
        self._job_repo = job_repo

    async def find_eligible_pending_jobs(self) -> list[Job]:
        """Return all pending jobs whose retry_after time has passed."""
        return await self._job_repo.find(
            {"status": JobStatus.PENDING, "retry_after": {"$lte": datetime.now(UTC)}}
        )

    async def mark_processing(self, job_id: PydanticObjectId) -> None:
        """Update a job's status to PROCESSING."""
        job = await self.get_one(job_id)
        await job.set({Job.status: JobStatus.PROCESSING})

    async def mark_completed(self, job_id: PydanticObjectId) -> None:
        """Update a job's status to COMPLETED."""
        job = await self.get_one(job_id)
        await job.set({Job.status: JobStatus.COMPLETED})

    async def mark_failed(self, job_id: PydanticObjectId) -> None:
        """Increment attempts and update a job's status to FAILED."""
        job = await self.get_one(job_id)
        await job.set({Job.status: JobStatus.FAILED, Job.attempts: job.attempts + 1})

    async def mark_pending_with_retry(self, job_id: PydanticObjectId) -> None:
        """Increment attempts and reset a job to PENDING with exponential backoff retry time."""
        job = await self.get_one(job_id)
        new_attempts = job.attempts + 1
        retry_after = datetime.now(UTC) + timedelta(seconds=2**new_attempts)
        await job.set(
            {
                Job.status: JobStatus.PENDING,
                Job.attempts: new_attempts,
                Job.retry_after: retry_after,
            }
        )

    async def get_one(self, job_id: PydanticObjectId) -> Job:
        """Returns a single Job or raises a DocumentNotFound exception if no Job is found"""
        job = await Job.get(job_id)

        if job is not None:
            return job
        raise DocumentNotFound(f"Job with id {job_id} not found")
