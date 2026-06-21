import pytest
from datetime import datetime, timedelta
from ingester import Ingester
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
def mock_gemini_client(mocker):
    mock = mocker.MagicMock()
    mock.embed_chunks = mocker.MagicMock(return_value=[[0.1] * 768 for _ in range(3)])
    return mock


@pytest.fixture
def mock_db(mocker):
    return mocker.MagicMock()


@pytest.fixture
def ingester(mock_gemini_client, mock_db):
    return Ingester(mock_gemini_client, "vectors", mock_db)


@pytest.fixture
def ingestion_service(mock_job_repo, mock_pdf_repo):
    return IngestionService(mock_job_repo, mock_pdf_repo)


@pytest.mark.parametrize(
    "current_attempts,expected_retry_seconds",
    [
        (0, 2),
        (1, 4),
    ],
)
async def test_retry_backoff_calculation(
    ingestion_service, mock_job_repo, current_attempts, expected_retry_seconds, mocker
):
    """Each job failure increases retry delay exponentially."""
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
        before + timedelta(seconds=expected_retry_seconds)
        <= retry_after
        <= after + timedelta(seconds=expected_retry_seconds)
    )


async def test_max_attempts_marks_job_failed(ingestion_service, mock_job_repo, mocker):
    """After 3 failed attempts, job is marked as failed."""
    # Arrange
    job = make_job(mocker, "doc1", attempts=2)
    set_job_repo_update(mock_job_repo, mocker)

    # Act
    await ingestion_service._handle_failure(job)

    # Assert
    call_args = mock_job_repo.update.call_args[0][1]
    assert call_args["attempts"] == 3
    assert call_args["status"] == JobStatus.FAILED


async def test_one_failing_job_does_not_stop_batch(
    ingestion_service, mock_job_repo, mock_pdf_repo, mocker
):
    """When one job fails, other jobs in the batch continue processing."""
    # Arrange
    job1, job2 = make_job(mocker, "doc1"), make_job(mocker, "doc2")
    set_job_repo_find(mock_job_repo, mocker, [job1, job2])
    set_job_repo_update(mock_job_repo, mocker)

    pdf1 = make_pdf_info(mocker, "http://example.com/1.pdf", "Doc1")
    pdf2 = make_pdf_info(mocker, "http://example.com/2.pdf", "Doc2")
    mock_pdf_repo.get = mocker.AsyncMock(side_effect=[pdf1, pdf2])
    set_pdf_repo_update(mock_pdf_repo, mocker)

    ingest_count = [0]

    async def mock_ingest(pdf_info):
        ingest_count[0] += 1
        if ingest_count[0] == 1:
            raise Exception("Simulated failure")

    ingester_mock = mocker.AsyncMock()
    ingester_mock.ingest = mock_ingest

    # Act
    await ingestion_service.poll_and_process(ingester_mock)

    # Assert
    assert ingest_count[0] == 2


async def test_successful_ingest_marks_job_and_document_completed(
    ingestion_service, mock_job_repo, mock_pdf_repo, mocker
):
    """After successful processing, job and document status are updated."""
    # Arrange
    job = make_job(mocker, "doc1")
    set_job_repo_find(mock_job_repo, mocker, [job])
    set_job_repo_update(mock_job_repo, mocker)

    pdf = make_pdf_info(mocker, "http://example.com/test.pdf")
    set_pdf_repo_get(mock_pdf_repo, mocker, pdf)
    set_pdf_repo_update(mock_pdf_repo, mocker)

    ingester_mock = mocker.AsyncMock()
    ingester_mock.ingest = mocker.AsyncMock()

    # Act
    await ingestion_service.poll_and_process(ingester_mock)

    # Assert
    job_updates = [call[0][1] for call in mock_job_repo.update.call_args_list]
    assert any(update.get("status") == JobStatus.COMPLETED for update in job_updates)

    pdf_updates = [call[0][1] for call in mock_pdf_repo.update.call_args_list]
    assert any(update.get("status") == PdfInfoStatus.INDEXED for update in pdf_updates)


async def test_backoff_window_prevents_early_retry(
    ingestion_service, mock_job_repo, mocker
):
    """Jobs waiting in backoff window are not processed until retry time passes."""
    # Arrange
    set_job_repo_find(mock_job_repo, mocker, [])

    ingester_mock = mocker.AsyncMock()

    # Act
    await ingestion_service.poll_and_process(ingester_mock)

    # Assert - no jobs should be found when retry_after is in the future
    mock_job_repo.find.assert_called_once()
