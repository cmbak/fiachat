from typing import Any
from repositories.base import BaseRepository
from models.job import Job


class JobRepository(BaseRepository[Job]):
    """Repository for Job documents providing data access operations."""

    def __init__(self, db: Any) -> None:
        """Initialize JobRepository with database connection."""
        super().__init__(db)
        self.model = Job
