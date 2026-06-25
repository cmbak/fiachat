import pytest
from datetime import datetime, timedelta, timezone
from services.job_service import JobService
from models.job_status import JobStatus
from .utils import make_job


@pytest.fixture
def mock_job_repo(mocker):
    """Fixture for mocked JobRepository."""
    return mocker.AsyncMock()


@pytest.fixture
def job_service(mock_job_repo):
    """Fixture for JobService with mocked repository."""
    return JobService(mock_job_repo)


@pytest.fixture
def mock_job_class(mocker):
    """Patch the Job class in job_service so Beanie class-level field access works in tests."""
    mock_cls = mocker.MagicMock()
    mock_cls.retry_after.__le__.return_value = mocker.MagicMock()
    mocker.patch("services.job_service.Job", mock_cls)
    return mock_cls


async def test_find_eligible_pending_jobs_returns_matching_jobs(job_service, mock_job_class, mock_job_repo, mocker):
    """Test find_eligible_pending_jobs() passes a Beanie filter to the repository and returns results."""
    # Arrange
    job = make_job(mocker, "doc1")
    mock_job_repo.find = mocker.AsyncMock(return_value=[job])

    # Act
    result = await job_service.find_eligible_pending_jobs()

    # Assert
    mock_job_repo.find.assert_called_once()
    assert result == [job]


async def test_find_eligible_pending_jobs_returns_empty_when_none_eligible(job_service, mock_job_class, mock_job_repo, mocker):
    """Test find_eligible_pending_jobs() returns empty list when no jobs match."""
    # Arrange
    mock_job_repo.find = mocker.AsyncMock(return_value=[])

    # Act
    result = await job_service.find_eligible_pending_jobs()

    # Assert
    assert result == []


async def test_mark_processing_sets_status(job_service, mock_job_class, mocker):
    """Test mark_processing() fetches job by ID and sets status to PROCESSING."""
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
    """Test mark_completed() fetches job by ID and sets status to COMPLETED."""
    # Arrange
    job = make_job(mocker, "job1")
    mock_job_class.get = mocker.AsyncMock(return_value=job)

    # Act
    await job_service.mark_completed("job1")

    # Assert
    mock_job_class.get.assert_called_once_with("job1")
    job.set.assert_called_once()
    assert JobStatus.COMPLETED in job.set.call_args[0][0].values()


async def test_mark_failed_sets_status_and_increments_attempts(job_service, mock_job_class, mocker):
    """Test mark_failed() sets status FAILED and increments attempts from the stored value."""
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


async def test_mark_pending_with_retry_sets_status_and_retry_time(job_service, mock_job_class, mocker):
    """Test mark_pending_with_retry() sets PENDING, increments attempts, and sets a future retry_after."""
    # Arrange
    job = make_job(mocker, "job1", attempts=1)
    mock_job_class.get = mocker.AsyncMock(return_value=job)
    before = datetime.now(timezone.utc)

    # Act
    await job_service.mark_pending_with_retry("job1")
    after = datetime.now(timezone.utc)

    # Assert
    job.set.assert_called_once()
    call_values = job.set.call_args[0][0].values()
    assert JobStatus.PENDING in call_values
    assert 2 in call_values

    retry_after = next(v for v in call_values if isinstance(v, datetime))
    expected_delay = timedelta(seconds=2 ** 2)
    assert before + expected_delay <= retry_after <= after + expected_delay
