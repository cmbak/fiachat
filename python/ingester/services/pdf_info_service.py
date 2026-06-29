from typing import Optional

from beanie import PydanticObjectId

from models.pdf_info import PdfInfo
from models.pdf_info_status import PdfInfoStatus
from repositories.pdf_info_repository import PdfInfoRepository


class PdfInfoService:
    """Domain service for PdfInfo operations."""

    def __init__(self, pdf_repo: PdfInfoRepository) -> None:
        """Initialize with a PdfInfoRepository."""
        self._pdf_repo = pdf_repo

    async def get_by_id(self, pdf_id: PydanticObjectId) -> Optional[PdfInfo]:
        """Retrieve a PdfInfo document by its ID."""
        return await self._pdf_repo.get(pdf_id)

    async def mark_indexed(self, pdf_id: PydanticObjectId) -> None:
        """Update a PdfInfo's status to INDEXED."""
        pdf_info = await self._pdf_repo.get(pdf_id)
        await pdf_info.set({PdfInfo.status: PdfInfoStatus.INDEXED})
