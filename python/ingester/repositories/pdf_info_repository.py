from typing import Any
from repositories.base import BaseRepository
from models.pdf_info import PdfInfo


class PdfInfoRepository(BaseRepository[PdfInfo]):
    """Repository for PdfInfo documents providing data access operations."""

    def __init__(self, db: Any) -> None:
        """Initialize PdfInfoRepository with database connection."""
        super().__init__(db)
        self.model = PdfInfo
