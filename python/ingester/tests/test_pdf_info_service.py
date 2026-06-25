import pytest
from services.pdf_info_service import PdfInfoService
from models.pdf_info_status import PdfInfoStatus
from .utils import make_pdf_info


@pytest.fixture
def mock_pdf_repo(mocker):
    """Fixture for mocked PdfInfoRepository."""
    return mocker.AsyncMock()


@pytest.fixture
def pdf_info_service(mock_pdf_repo):
    """Fixture for PdfInfoService with mocked repository."""
    return PdfInfoService(mock_pdf_repo)


@pytest.fixture
def mock_pdf_class(mocker):
    """Patch the PdfInfo class in pdf_info_service so Beanie class-level field access works in tests."""
    mock_cls = mocker.MagicMock()
    mocker.patch("services.pdf_info_service.PdfInfo", mock_cls)
    return mock_cls


async def test_get_by_id_valid_id_returns_pdf_info(pdf_info_service, mock_pdf_repo, mocker):
    """Test get_by_id() returns PdfInfo when the document exists."""
    # Arrange
    pdf = make_pdf_info(mocker, "http://example.com/doc.pdf")
    mock_pdf_repo.get = mocker.AsyncMock(return_value=pdf)

    # Act
    result = await pdf_info_service.get_by_id("http://example.com/doc.pdf")

    # Assert
    mock_pdf_repo.get.assert_called_once_with("http://example.com/doc.pdf")
    assert result == pdf


async def test_get_by_id_missing_id_returns_none(pdf_info_service, mock_pdf_repo, mocker):
    """Test get_by_id() returns None when the document does not exist."""
    # Arrange
    mock_pdf_repo.get = mocker.AsyncMock(return_value=None)

    # Act
    result = await pdf_info_service.get_by_id("missing")

    # Assert
    assert result is None


async def test_mark_indexed_updates_status(pdf_info_service, mock_pdf_class, mock_pdf_repo, mocker):
    """Test mark_indexed() fetches PdfInfo and sets status to INDEXED."""
    # Arrange
    pdf = make_pdf_info(mocker, "http://example.com/doc.pdf")
    mock_pdf_repo.get = mocker.AsyncMock(return_value=pdf)

    # Act
    await pdf_info_service.mark_indexed("http://example.com/doc.pdf")

    # Assert
    mock_pdf_repo.get.assert_called_once_with("http://example.com/doc.pdf")
    pdf.set.assert_called_once()
    assert PdfInfoStatus.INDEXED in pdf.set.call_args[0][0].values()
