import pytest
from beanie.exceptions import DocumentNotFound
from services.ingestion_service import IngestionService
from models.job_status import JobStatus
from models.pdf_info_status import PdfInfoStatus
from .utils import make_job, make_pdf_info


@pytest.fixture
def mock_job_service(mocker):
    """Fixture for mocked JobService."""
    mock = mocker.AsyncMock()
    return mock


@pytest.fixture
def mock_pdf_info_service(mocker):
    """Fixture for mocked PdfInfoService."""
    mock = mocker.AsyncMock()
    return mock


@pytest.fixture
def ingestion_service(mock_job_service, mock_pdf_info_service):
    """Fixture for IngestionService with mocked services."""
    return IngestionService(mock_job_service, mock_pdf_info_service)


# poll_and_process tests


async def test_poll_and_process_finds_eligible_jobs(
    ingestion_service, mock_job_service, mock_pdf_info_service, mocker
):
    """Test poll_and_process() delegates to job_service.find_eligible_pending_jobs()."""
    # Arrange
    job = make_job(mocker, "doc1")
    mock_job_service.find_eligible_pending_jobs = mocker.AsyncMock(return_value=[job])
    mock_pdf_info_service.get_by_id = mocker.AsyncMock(
        return_value=make_pdf_info(mocker, "http://example.com/doc.pdf")
    )

    ingester = mocker.AsyncMock()

    # Act
    await ingestion_service.poll_and_process(ingester)

    # Assert
    mock_job_service.find_eligible_pending_jobs.assert_called_once()


async def test_poll_and_process_skips_backoff_window(
    ingestion_service, mock_job_service, mocker
):
    """Test poll_and_process() does not process jobs when none are eligible."""
    # Arrange
    mock_job_service.find_eligible_pending_jobs = mocker.AsyncMock(return_value=[])
    ingester = mocker.AsyncMock()

    # Act
    await ingestion_service.poll_and_process(ingester)

    # Assert
    mock_job_service.find_eligible_pending_jobs.assert_called_once()
    mock_job_service.mark_processing.assert_not_called()


async def test_poll_and_process_marks_job_processing(
    ingestion_service, mock_job_service, mock_pdf_info_service, mocker
):
    """Test poll_and_process() marks job as PROCESSING before ingest."""
    # Arrange
    job = make_job(mocker, "doc1")
    mock_job_service.find_eligible_pending_jobs = mocker.AsyncMock(return_value=[job])
    mock_pdf_info_service.get_by_id = mocker.AsyncMock(
        return_value=make_pdf_info(mocker, "http://example.com/doc.pdf")
    )

    ingester = mocker.AsyncMock()

    # Act
    await ingestion_service.poll_and_process(ingester)

    # Assert
    mock_job_service.mark_processing.assert_called_once_with(job.id)


async def test_poll_and_process_retrieves_linked_pdf_info(
    ingestion_service, mock_job_service, mock_pdf_info_service, mocker
):
    """Test poll_and_process() retrieves linked PdfInfo for each job."""
    # Arrange
    job = make_job(mocker, "pdf123")
    mock_job_service.find_eligible_pending_jobs = mocker.AsyncMock(return_value=[job])
    mock_pdf_info_service.get_by_id = mocker.AsyncMock(
        return_value=make_pdf_info(mocker, "http://example.com/doc.pdf")
    )

    ingester = mocker.AsyncMock()

    # Act
    await ingestion_service.poll_and_process(ingester)

    # Assert
    mock_pdf_info_service.get_by_id.assert_called_once_with("pdf123")


async def test_poll_and_process_handles_missing_pdf_info(
    ingestion_service, mock_job_service, mock_pdf_info_service, mocker
):
    """Test poll_and_process() handles missing PdfInfo by scheduling retry."""
    # Arrange
    job = make_job(mocker, "missing_pdf")
    mock_job_service.find_eligible_pending_jobs = mocker.AsyncMock(return_value=[job])
    mock_pdf_info_service.get_by_id = mocker.AsyncMock(return_value=None)

    ingester = mocker.AsyncMock()

    # Act
    await ingestion_service.poll_and_process(ingester)

    # Assert - job should be scheduled for retry, not completed
    mock_job_service.mark_pending_with_retry.assert_called_once_with(job.id)


async def test_poll_and_process_marks_job_completed_on_success(
    ingestion_service, mock_job_service, mock_pdf_info_service, mocker
):
    """Test poll_and_process() marks job COMPLETED and pdf INDEXED on success."""
    # Arrange
    job = make_job(mocker, "doc1")
    pdf = make_pdf_info(mocker, "http://example.com/doc.pdf")
    mock_job_service.find_eligible_pending_jobs = mocker.AsyncMock(return_value=[job])
    mock_pdf_info_service.get_by_id = mocker.AsyncMock(return_value=pdf)

    ingester = mocker.AsyncMock()

    # Act
    await ingestion_service.poll_and_process(ingester)

    # Assert
    mock_job_service.mark_completed.assert_called_once_with(job.id)
    mock_pdf_info_service.mark_indexed.assert_called_once_with(pdf.id)


@pytest.mark.parametrize(
    "current_attempts,expected_method",
    [
        (0, "mark_pending_with_retry"),
        (1, "mark_pending_with_retry"),
        (2, "mark_failed"),
    ],
)
async def test_handle_failure_routes_by_attempt_count(
    ingestion_service, mock_job_service, current_attempts, expected_method, mocker
):
    """Test _handle_failure() calls mark_failed after max attempts, retry otherwise."""
    # Arrange
    job = make_job(mocker, "doc1", attempts=current_attempts)

    # Act
    await ingestion_service._handle_failure(job)

    # Assert
    getattr(mock_job_service, expected_method).assert_called_once_with(job.id)


async def test_job_isolation_one_failure_does_not_stop_others(
    ingestion_service, mock_job_service, mock_pdf_info_service, mocker
):
    """Test job isolation: one job failure doesn't stop others."""
    # Arrange
    job1 = make_job(mocker, "doc1")
    job2 = make_job(mocker, "doc2")
    mock_job_service.find_eligible_pending_jobs = mocker.AsyncMock(return_value=[job1, job2])

    pdf1 = make_pdf_info(mocker, "http://example.com/1.pdf")
    pdf2 = make_pdf_info(mocker, "http://example.com/2.pdf")
    mock_pdf_info_service.get_by_id = mocker.AsyncMock(side_effect=[pdf1, pdf2])

    ingest_call_count = [0]

    async def mock_ingest(pdf):
        ingest_call_count[0] += 1
        if ingest_call_count[0] == 1:
            raise Exception("Simulated failure on first job")

    ingester = mocker.AsyncMock()
    ingester.ingest = mock_ingest

    # Act
    await ingestion_service.poll_and_process(ingester)

    # Assert - both jobs should have been attempted
    assert ingest_call_count[0] == 2
    assert mock_job_service.mark_processing.call_count == 2
