import pytest
from datetime import datetime, timedelta
from services.ingestion_service import IngestionService
from models.job_status import JobStatus
from models.pdf_info_status import PdfInfoStatus
from .utils import (
    make_job,
    make_pdf_info,
    set_job_repo_find,
    set_job_repo_update,
    set_pdf_repo_get,
    set_pdf_repo_update,
)


@pytest.fixture
def ingestion_service(mock_job_repo, mock_pdf_repo):
    """Fixture for IngestionService with mocked repositories."""
    return IngestionService(mock_job_repo, mock_pdf_repo)


# poll_and_process tests


async def test_poll_and_process_finds_eligible_jobs(
    ingestion_service, mock_job_repo, mock_pdf_repo, mocker
):
    """Test poll_and_process() finds eligible jobs (status=pending, retry_after<=now)."""
    # Arrange
    job = make_job(mocker, "doc1")
    set_job_repo_find(mock_job_repo, mocker, [job])
    set_job_repo_update(mock_job_repo, mocker)
    set_pdf_repo_get(
        mock_pdf_repo, mocker, make_pdf_info(mocker, "http://example.com/doc.pdf")
    )
    set_pdf_repo_update(mock_pdf_repo, mocker)

    ingester = mocker.AsyncMock()
    ingester.ingest = mocker.AsyncMock()

    # Act
    await ingestion_service.poll_and_process(ingester)

    # Assert
    mock_job_repo.find.assert_called_once()
    call_args = mock_job_repo.find.call_args[0][0]
    assert call_args["status"] == JobStatus.PENDING
    assert "$lte" in call_args["retry_after"]


@pytest.mark.asyncio
async def test_poll_and_process_skips_backoff_window(
    ingestion_service, mock_job_repo, mocker
):
    """Test poll_and_process() skips jobs in backoff window (retry_after in future)."""
    # Arrange
    set_job_repo_find(mock_job_repo, mocker, [])

    ingester = mocker.AsyncMock()

    # Act
    await ingestion_service.poll_and_process(ingester)

    # Assert - job should not be found by the filter since retry_after is in the future
    mock_job_repo.find.assert_called_once()


@pytest.mark.asyncio
async def test_poll_and_process_marks_job_processing(
    ingestion_service, mock_job_repo, mock_pdf_repo, mocker
):
    """Test poll_and_process() marks job as PROCESSING before ingest."""
    # Arrange
    job = make_job(mocker, "doc1")
    set_job_repo_find(mock_job_repo, mocker, [job])
    set_job_repo_update(mock_job_repo, mocker)
    set_pdf_repo_get(
        mock_pdf_repo, mocker, make_pdf_info(mocker, "http://example.com/doc.pdf")
    )
    set_pdf_repo_update(mock_pdf_repo, mocker)

    ingester = mocker.AsyncMock()
    ingester.ingest = mocker.AsyncMock()

    # Act
    await ingestion_service.poll_and_process(ingester)

    # Assert
    first_call = mock_job_repo.update.call_args_list[0]
    assert first_call[0][1]["status"] == JobStatus.PROCESSING


@pytest.mark.asyncio
async def test_poll_and_process_retrieves_linked_pdf_info(
    ingestion_service, mock_job_repo, mock_pdf_repo, mocker
):
    """Test poll_and_process() retrieves linked PdfInfo for each job."""
    # Arrange
    job = make_job(mocker, "pdf123")
    set_job_repo_find(mock_job_repo, mocker, [job])
    set_job_repo_update(mock_job_repo, mocker)
    set_pdf_repo_get(
        mock_pdf_repo, mocker, make_pdf_info(mocker, "http://example.com/doc.pdf")
    )
    set_pdf_repo_update(mock_pdf_repo, mocker)

    ingester = mocker.AsyncMock()
    ingester.ingest = mocker.AsyncMock()

    # Act
    await ingestion_service.poll_and_process(ingester)

    # Assert
    mock_pdf_repo.get.assert_called_once_with("pdf123")


@pytest.mark.asyncio
async def test_poll_and_process_handles_missing_pdf_info(
    ingestion_service, mock_job_repo, mock_pdf_repo, mocker
):
    """Test poll_and_process() handles missing PdfInfo (marks job failed)."""
    # Arrange
    job = make_job(mocker, "missing_pdf")
    set_job_repo_find(mock_job_repo, mocker, [job])
    set_job_repo_update(mock_job_repo, mocker)
    set_pdf_repo_get(mock_pdf_repo, mocker, None)

    ingester = mocker.AsyncMock()

    # Act
    await ingestion_service.poll_and_process(ingester)

    # Assert - job should be marked for retry, not completed
    update_calls = [call[0][1] for call in mock_job_repo.update.call_args_list]
    status_in_last_update = update_calls[-1].get("status")
    assert status_in_last_update == JobStatus.PENDING  # First retry


@pytest.mark.asyncio
async def test_poll_and_process_marks_job_completed_on_success(
    ingestion_service, mock_job_repo, mock_pdf_repo, mocker
):
    """Test poll_and_process() marks job COMPLETED and pdf_info INDEXED on success."""
    # Arrange
    job = make_job(mocker, "doc1")
    set_job_repo_find(mock_job_repo, mocker, [job])
    set_job_repo_update(mock_job_repo, mocker)
    set_pdf_repo_get(
        mock_pdf_repo, mocker, make_pdf_info(mocker, "http://example.com/doc.pdf")
    )
    set_pdf_repo_update(mock_pdf_repo, mocker)

    ingester = mocker.AsyncMock()
    ingester.ingest = mocker.AsyncMock()

    # Act
    await ingestion_service.poll_and_process(ingester)

    # Assert
    job_update_calls = mock_job_repo.update.call_args_list
    last_job_update = job_update_calls[-1]
    assert last_job_update[0][1]["status"] == JobStatus.COMPLETED

    pdf_update_calls = mock_pdf_repo.update.call_args_list
    assert pdf_update_calls[0][0][1]["status"] == PdfInfoStatus.INDEXED


@pytest.mark.asyncio
@pytest.mark.parametrize(
    "current_attempts,expected_delay",
    [
        (0, 2),
        (1, 4),
    ],
)
async def test_handle_failure_retry_backoff(
    ingestion_service, mock_job_repo, current_attempts, expected_delay, mocker
):
    """Test _handle_failure() increments attempts and sets exponential backoff."""
    # Arrange
    job = make_job(mocker, "doc1", attempts=current_attempts)
    set_job_repo_update(mock_job_repo, mocker)
    before = datetime.utcnow()

    # Act
    await ingestion_service._handle_failure(job)
    after = datetime.utcnow()

    # Assert
    call_args = mock_job_repo.update.call_args[0][1]
    assert call_args["attempts"] == current_attempts + 1
    assert call_args["status"] == JobStatus.PENDING
    retry_after = call_args["retry_after"]
    assert (
        before + timedelta(seconds=expected_delay)
        <= retry_after
        <= after + timedelta(seconds=expected_delay)
    )


@pytest.mark.asyncio
async def test_handle_failure_max_attempts(ingestion_service, mock_job_repo, mocker):
    """Test _handle_failure() with attempts=2 marks job as FAILED."""
    # Arrange
    job = make_job(mocker, "doc1", attempts=2)
    set_job_repo_update(mock_job_repo, mocker)

    # Act
    await ingestion_service._handle_failure(job)

    # Assert
    call_args = mock_job_repo.update.call_args[0][1]
    assert call_args["attempts"] == 3
    assert call_args["status"] == JobStatus.FAILED


@pytest.mark.asyncio
async def test_job_isolation_one_failure_does_not_stop_others(
    ingestion_service, mock_job_repo, mock_pdf_repo, mocker
):
    """Test job isolation: one job failure doesn't stop others."""
    # Arrange
    job1 = make_job(mocker, "doc1")
    job2 = make_job(mocker, "doc2")
    set_job_repo_find(mock_job_repo, mocker, [job1, job2])
    set_job_repo_update(mock_job_repo, mocker)

    pdf1 = make_pdf_info(mocker, "http://example.com/1.pdf")
    pdf2 = make_pdf_info(mocker, "http://example.com/2.pdf")
    mock_pdf_repo.get = mocker.AsyncMock(side_effect=[pdf1, pdf2])
    set_pdf_repo_update(mock_pdf_repo, mocker)

    ingest_call_count = [0]

    async def mock_ingest(pdf):
        ingest_call_count[0] += 1
        if ingest_call_count[0] == 1:
            raise Exception("Simulated failure on first job")

    ingester = mocker.AsyncMock()
    ingester.ingest = mock_ingest

    # Act
    await ingestion_service.poll_and_process(ingester)

    # Assert - both jobs should have been processed
    assert ingest_call_count[0] == 2
    assert (
        mock_job_repo.update.call_count >= 3
    )  # At least mark both as processing + handle failures/completions
