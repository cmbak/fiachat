from datetime import datetime
from beanie import Document
from models.job_status import JobStatus


class Job(Document):
  document_id: str
  status: JobStatus
  attempts: int
  retry_after: datetime