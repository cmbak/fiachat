from datetime import UTC, datetime, timedelta

import pytest
from beanie.exceptions import DocumentNotFound
from models.job_status import JobStatus
from services.job_service import JobService

from .utils import make_job


@pytest.fixture
def mock_job_repo(mocker):
    return mocker.AsyncMock()


@pytest.fixture
def job_service(mock_job_repo):
    return JobService(mock_job_repo)


@pytest.fixture
def mock_job_class(mocker):
    mock_cls = mocker.MagicMock()
    mock_cls.retry_after.__le__.return_value = mocker.MagicMock()
    mocker.patch("services.job_service.Job", mock_cls)
    return mock_cls


async def test_find_eligible_pending_jobs_returns_matching_jobs(
    job_service, mock_job_repo, mocker
):
    # Arrange
    job = make_job(mocker, "doc1")
    mock_job_repo.find = mocker.AsyncMock(return_value=[job])

    # Act
    result = await job_service.find_eligible_pending_jobs()

    # Assert
    mock_job_repo.find.assert_called_once()
    assert result == [job]


async def test_find_eligible_pending_jobs_returns_empty_when_none_eligible(
    job_service, mock_job_repo, mocker
):
    # Arrange
    mock_job_repo.find = mocker.AsyncMock(return_value=[])

    # Act
    result = await job_service.find_eligible_pending_jobs()

    # Assert
    assert result == []


async def test_mark_processing_sets_status(job_service, mock_job_class, mocker):
    # Arrange
    job = make_job(mocker, "job1")
    mock_job_class.get = mocker.AsyncMock(return_value=job)

    # Act
    await job_service.mark_processing("job1")

    # Assert
    mock_job_class.get.assert_called_once_with("job1")
    job.set.assert_called_once()
    assert JobStatus.PROCESSING in job.set.call_args[0][0].values()


async def test_mark_completed_sets_status(job_service, mock_job_class, mocker):
    # Arrange
    job = make_job(mocker, "job1")
    mock_job_class.get = mocker.AsyncMock(return_value=job)

    # Act
    await job_service.mark_completed("job1")

    # Assert
    mock_job_class.get.assert_called_once_with("job1")
    job.set.assert_called_once()
    assert JobStatus.COMPLETED in job.set.call_args[0][0].values()


async def test_mark_failed_sets_status_and_increments_attempts(
    job_service, mock_job_class, mocker
):
    # Arrange
    job = make_job(mocker, "job1", attempts=2)
    mock_job_class.get = mocker.AsyncMock(return_value=job)

    # Act
    await job_service.mark_failed("job1")

    # Assert
    job.set.assert_called_once()
    call_values = job.set.call_args[0][0].values()
    assert JobStatus.FAILED in call_values
    assert 3 in call_values


async def test_mark_pending_with_retry_sets_status_and_retry_time(
    job_service, mock_job_class, mocker
):
    # Arrange
    job = make_job(mocker, "job1", attempts=1)
    mock_job_class.get = mocker.AsyncMock(return_value=job)
    before = datetime.now(UTC)

    # Act
    await job_service.mark_pending_with_retry("job1")
    after = datetime.now(UTC)

    # Assert
    job.set.assert_called_once()
    call_values = job.set.call_args[0][0].values()
    assert JobStatus.PENDING in call_values
    assert 2 in call_values

    retry_after = next(v for v in call_values if isinstance(v, datetime))
    expected_delay = timedelta(seconds=2**2)
    assert before + expected_delay <= retry_after <= after + expected_delay


async def get_one_job_exists_returns_job(mocker, mock_job_class, job_service):
    # Arrange
    existing_job = make_job(mocker, "job1")
    mock_job_class.get = mocker.AsyncMock(return_value=existing_job)

    # Act
    job = await job_service.get_one("job1")

    # Assert
    assert job is not None


async def get_one_job_does_not_exist_raises_DocumentNotFound_exception(job_service):
    with pytest.raises(DocumentNotFound) as excinfo:
        # Arrange/Act
        await job_service.get_one("job1")

        # Assert
        assert "Job with id job1 not found" in str(excinfo)
