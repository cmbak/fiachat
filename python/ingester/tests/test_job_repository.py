import pytest
from repositories.job_repository import JobRepository
from models.job import Job
from models.job_status import JobStatus
from .utils import make_job


@pytest.fixture
def job_repository(mock_db, mocker):
    return JobRepository(mock_db)


async def test_get_returns_job_document(job_repository, mocker):
    # Arrange
    job = make_job(mocker, "doc1")
    Job.get = mocker.AsyncMock(return_value=job)

    # Act
    result = await job_repository.get("job123")

    # Assert
    assert result == job


async def test_find_with_status_filter_returns_pending_jobs(job_repository, mocker):
    # Arrange
    job1 = make_job(mocker, "doc1")
    job2 = make_job(mocker, "doc2")
    mock_find = mocker.AsyncMock()
    mock_find.to_list = mocker.AsyncMock(return_value=[job1, job2])
    Job.find = mocker.MagicMock(return_value=mock_find)

    # Act
    result = await job_repository.find({"status": JobStatus.PENDING})

    # Assert
    assert len(result) == 2


async def test_update_changes_job_status(job_repository, mocker):
    # Arrange
    job = make_job(mocker, "doc1")
    job.save = mocker.AsyncMock()
    Job.get = mocker.AsyncMock(return_value=job)

    # Act
    await job_repository.update("job123", {"status": JobStatus.COMPLETED})

    # Assert
    assert job.status == JobStatus.COMPLETED
    job.save.assert_called_once()
