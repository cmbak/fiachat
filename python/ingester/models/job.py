from datetime import datetime

import pymongo
from beanie import Document, PydanticObjectId

from models.job_status import JobStatus


class Job(Document):
    _id: PydanticObjectId
    document_id: PydanticObjectId
    status: JobStatus
    attempts: int
    retry_after: datetime

    class Settings:
        name = "jobs"
        indexes = ["status", [("status", pymongo.ASCENDING)]]
