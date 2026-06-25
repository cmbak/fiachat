import pytest
from datetime import datetime
from repositories.base import BaseRepository
from models.job import Job
from models.job_status import JobStatus
from .utils import make_job


@pytest.fixture
def base_repository(mock_db, mocker):
    repo = BaseRepository(mock_db)
    repo.model = mocker.AsyncMock()
    return repo


async def test_get_valid_id_returns_document(base_repository, mocker):
    # Arrange
    job = make_job(mocker, "doc1")
    base_repository.model.get = mocker.AsyncMock(return_value=job)

    # Act
    result = await base_repository.get("job123")

    # Assert
    assert result == job
    base_repository.model.get.assert_called_once_with("job123")


async def test_get_invalid_id_returns_none(base_repository, mocker):
    # Arrange
    base_repository.model.get = mocker.AsyncMock(return_value=None)

    # Act
    result = await base_repository.get("nonexistent")

    # Assert
    assert result is None


async def test_find_with_filters_returns_matching_documents(base_repository, mocker):
    # Arrange
    job1 = make_job(mocker, "doc1")
    job2 = make_job(mocker, "doc2")
    mock_find = mocker.AsyncMock()
    mock_find.to_list = mocker.AsyncMock(return_value=[job1, job2])
    base_repository.model.find = mocker.MagicMock(return_value=mock_find)

    # Act
    result = await base_repository.find({"status": JobStatus.PENDING})

    # Assert
    assert result == [job1, job2]
    base_repository.model.find.assert_called_once()


async def test_find_no_matches_returns_empty_list(base_repository, mocker):
    # Arrange
    mock_find = mocker.AsyncMock()
    mock_find.to_list = mocker.AsyncMock(return_value=[])
    base_repository.model.find = mocker.MagicMock(return_value=mock_find)

    # Act
    result = await base_repository.find({"status": "nonexistent"})

    # Assert
    assert result == []


async def test_update_valid_id_modifies_and_persists_document(base_repository, mocker):
    # Arrange
    job = make_job(mocker, "doc1", attempts=0)
    base_repository.model.get = mocker.AsyncMock(return_value=job)
    job.save = mocker.AsyncMock()

    # Act
    result = await base_repository.update(
        "job123", {"attempts": 1, "status": JobStatus.PROCESSING}
    )

    # Assert
    assert result.attempts == 1
    assert result.status == JobStatus.PROCESSING
    job.save.assert_called_once()


async def test_update_invalid_id_raises_attribute_error(base_repository, mocker):
    # Arrange
    base_repository.model.get = mocker.AsyncMock(return_value=None)

    # Act & Assert
    with pytest.raises(AttributeError):
        await base_repository.update("nonexistent", {"status": JobStatus.COMPLETED})


async def test_create_with_valid_data_persists_and_returns_document(base_repository, mocker):
    # Arrange
    job = make_job(mocker, "doc1", attempts=0)
    job.save = mocker.AsyncMock()
    base_repository.model = mocker.MagicMock(return_value=job)

    # Act
    result = await base_repository.create(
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
