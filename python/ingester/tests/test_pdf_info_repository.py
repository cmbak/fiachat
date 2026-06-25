import pytest
from repositories.pdf_info_repository import PdfInfoRepository
from models.pdf_info import PdfInfo
from models.pdf_info_status import PdfInfoStatus
from .utils import make_pdf_info


@pytest.fixture
def pdf_info_repository(mock_db, mocker):
    return PdfInfoRepository(mock_db)


async def test_get_returns_pdf_info_document(pdf_info_repository, mocker):
    # Arrange
    pdf = make_pdf_info(mocker, "http://example.com/doc.pdf")
    PdfInfo.get = mocker.AsyncMock(return_value=pdf)

    # Act
    result = await pdf_info_repository.get("pdf123")

    # Assert
    assert result == pdf


async def test_find_with_status_filter_returns_indexed_documents(pdf_info_repository, mocker):
    # Arrange
    pdf1 = make_pdf_info(mocker, "http://example.com/1.pdf", status=PdfInfoStatus.INDEXED)
    pdf2 = make_pdf_info(mocker, "http://example.com/2.pdf", status=PdfInfoStatus.INDEXED)
    mock_find = mocker.AsyncMock()
    mock_find.to_list = mocker.AsyncMock(return_value=[pdf1, pdf2])
    PdfInfo.find = mocker.MagicMock(return_value=mock_find)

    # Act
    result = await pdf_info_repository.find({"status": PdfInfoStatus.INDEXED})

    # Assert
    assert len(result) == 2
