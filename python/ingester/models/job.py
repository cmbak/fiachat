from datetime import datetime

import pymongo
from beanie import Document, PydanticObjectId
from pydantic import Field

from models.job_status import JobStatus


class Job(Document):
    _id: PydanticObjectId
    document_id: PydanticObjectId
    status: JobStatus
    attempts: int
    # retry_after: datetime TODO

    class Settings:
        name = "jobs"
        indexes = ["status", [("status", pymongo.ASCENDING)]]
