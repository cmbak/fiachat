import pytest
from datetime import datetime
from repositories.base import BaseRepository
from repositories.job_repository import JobRepository
from repositories.pdf_info_repository import PdfInfoRepository
from models.job import Job
from models.job_status import JobStatus
from models.pdf_info import PdfInfo
from models.pdf_info_status import PdfInfoStatus
from .utils import make_job, make_pdf_info


# BaseRepository tests


@pytest.mark.asyncio
async def test_base_repository_get_with_valid_id(mocker):
    """Test BaseRepository.get() with valid ID returns document."""
    # Arrange
    mock_db = mocker.MagicMock()
    repo = BaseRepository(mock_db)
    repo.model = mocker.AsyncMock()

    job = make_job(mocker, "doc1")
    repo.model.get = mocker.AsyncMock(return_value=job)

    # Act
    result = await repo.get("job123")

    # Assert
    assert result == job
    repo.model.get.assert_called_once_with("job123")


@pytest.mark.asyncio
async def test_base_repository_get_with_invalid_id(mocker):
    """Test BaseRepository.get() with invalid ID returns None."""
    # Arrange
    mock_db = mocker.MagicMock()
    repo = BaseRepository(mock_db)
    repo.model = mocker.AsyncMock()
    repo.model.get = mocker.AsyncMock(return_value=None)

    # Act
    result = await repo.get("nonexistent")

    # Assert
    assert result is None


@pytest.mark.asyncio
async def test_base_repository_find_with_filters(mocker):
    """Test BaseRepository.find() with filters returns list of matching documents."""
    # Arrange
    mock_db = mocker.MagicMock()
    repo = BaseRepository(mock_db)
    repo.model = mocker.AsyncMock()

    job1 = make_job(mocker, "doc1")
    job2 = make_job(mocker, "doc2")
    mock_find = mocker.AsyncMock()
    mock_find.to_list = mocker.AsyncMock(return_value=[job1, job2])
    repo.model.find = mocker.MagicMock(return_value=mock_find)

    # Act
    result = await repo.find({"status": JobStatus.PENDING})

    # Assert
    assert result == [job1, job2]
    repo.model.find.assert_called_once()


@pytest.mark.asyncio
async def test_base_repository_find_with_no_matches(mocker):
    """Test BaseRepository.find() with no matches returns empty list."""
    # Arrange
    mock_db = mocker.MagicMock()
    repo = BaseRepository(mock_db)
    repo.model = mocker.AsyncMock()

    mock_find = mocker.AsyncMock()
    mock_find.to_list = mocker.AsyncMock(return_value=[])
    repo.model.find = mocker.MagicMock(return_value=mock_find)

    # Act
    result = await repo.find({"status": "nonexistent"})

    # Assert
    assert result == []


@pytest.mark.asyncio
async def test_base_repository_update(mocker):
    """Test BaseRepository.update() modifies and persists document fields."""
    # Arrange
    mock_db = mocker.MagicMock()
    repo = BaseRepository(mock_db)
    repo.model = mocker.AsyncMock()

    job = make_job(mocker, "doc1", attempts=0)
    repo.model.get = mocker.AsyncMock(return_value=job)
    job.save = mocker.AsyncMock()

    # Act
    result = await repo.update(
        "job123", {"attempts": 1, "status": JobStatus.PROCESSING}
    )

    # Assert
    assert result.attempts == 1
    assert result.status == JobStatus.PROCESSING
    job.save.assert_called_once()


@pytest.mark.asyncio
async def test_base_repository_update_with_invalid_id(mocker):
    """Test BaseRepository.update() with invalid ID raises error."""
    # Arrange
    mock_db = mocker.MagicMock()
    repo = BaseRepository(mock_db)
    repo.model = mocker.AsyncMock()
    repo.model.get = mocker.AsyncMock(return_value=None)

    # Act & Assert
    with pytest.raises(AttributeError):
        await repo.update("nonexistent", {"status": JobStatus.COMPLETED})


@pytest.mark.asyncio
async def test_base_repository_create(mocker):
    """Test BaseRepository.create() persists new document and returns it."""
    # Arrange
    mock_db = mocker.MagicMock()
    repo = BaseRepository[Job](mock_db)

    def job_constructor(**kwargs):
        job = Job(**kwargs)
        job.save = mocker.AsyncMock()
        return job

    repo.model = job_constructor

    # Act
    result = await repo.create(
        {
            "document_id": "doc1",
            "status": JobStatus.PENDING,
            "attempts": 0,
            "retry_after": datetime.min,
        }
    )

    # Assert
    assert result.document_id == "doc1"
    assert result.status == JobStatus.PENDING
    result.save.assert_called_once()


# JobRepository tests


@pytest.mark.asyncio
async def test_job_repository_get(mocker):
    """Test JobRepository.get() returns Job document."""
    # Arrange
    mock_db = mocker.MagicMock()
    Job.get = mocker.AsyncMock()

    job = make_job(mocker, "doc1")
    Job.get = mocker.AsyncMock(return_value=job)

    repo = JobRepository(mock_db)

    # Act
    result = await repo.get("job123")

    # Assert
    assert result == job


@pytest.mark.asyncio
async def test_job_repository_find_pending(mocker):
    """Test JobRepository.find() with status filter returns pending jobs."""
    # Arrange
    mock_db = mocker.MagicMock()

    job1 = make_job(mocker, "doc1")
    job2 = make_job(mocker, "doc2")

    mock_find = mocker.AsyncMock()
    mock_find.to_list = mocker.AsyncMock(return_value=[job1, job2])
    Job.find = mocker.MagicMock(return_value=mock_find)

    repo = JobRepository(mock_db)

    # Act
    result = await repo.find({"status": JobStatus.PENDING})

    # Assert
    assert len(result) == 2


@pytest.mark.asyncio
async def test_job_repository_update_status(mocker):
    """Test JobRepository.update() changes job status."""
    # Arrange
    mock_db = mocker.MagicMock()

    job = make_job(mocker, "doc1")
    job.save = mocker.AsyncMock()
    Job.get = mocker.AsyncMock(return_value=job)

    repo = JobRepository(mock_db)

    # Act
    await repo.update("job123", {"status": JobStatus.COMPLETED})

    # Assert
    assert job.status == JobStatus.COMPLETED
    job.save.assert_called_once()


# PdfInfoRepository tests


@pytest.mark.asyncio
async def test_pdf_info_repository_get(mocker):
    """Test PdfInfoRepository.get() returns PdfInfo document."""
    # Arrange
    mock_db = mocker.MagicMock()

    pdf = make_pdf_info(mocker, "http://example.com/doc.pdf")
    PdfInfo.get = mocker.AsyncMock(return_value=pdf)

    repo = PdfInfoRepository(mock_db)

    # Act
    result = await repo.get("pdf123")

    # Assert
    assert result == pdf


@pytest.mark.asyncio
async def test_pdf_info_repository_find_indexed(mocker):
    """Test PdfInfoRepository.find() with status filter returns indexed documents."""
    # Arrange
    mock_db = mocker.MagicMock()

    pdf1 = make_pdf_info(mocker, "http://example.com/1.pdf")
    pdf1.status = PdfInfoStatus.INDEXED
    pdf2 = make_pdf_info(mocker, "http://example.com/2.pdf")
    pdf2.status = PdfInfoStatus.INDEXED

    mock_find = mocker.AsyncMock()
    mock_find.to_list = mocker.AsyncMock(return_value=[pdf1, pdf2])
    PdfInfo.find = mocker.MagicMock(return_value=mock_find)

    repo = PdfInfoRepository(mock_db)

    # Act
    result = await repo.find({"status": PdfInfoStatus.INDEXED})

    # Assert
    assert len(result) == 2
