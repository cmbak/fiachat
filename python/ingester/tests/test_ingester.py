import pytest
from datetime import datetime, timedelta
from ingester import Ingester
from models.job import Job
from models.job_status import JobStatus
from models.pdf_info import PdfInfo
from models.pdf_info_status import PdfInfoStatus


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


def make_job(doc_id, attempts=0, retry_after=None):
    """Create a Job object for testing."""
    return Job(
        document_id=doc_id,
        status=JobStatus.PENDING,
        attempts=attempts,
        retry_after=retry_after or datetime.min
    )


def make_pdf_info(url, title="Test"):
    """Create a PdfInfo object for testing."""
    return PdfInfo(
        url=url,
        title=title,
        publish_date="2026-01-01T00:00:00",
        status=PdfInfoStatus.PENDING_INDEXING
    )


@pytest.mark.asyncio
@pytest.mark.parametrize("current_attempts,expected_retry_seconds", [
    (0, 2),
    (1, 4),
])
async def test_retry_backoff_calculation(ingester, current_attempts, expected_retry_seconds):
    """Each job failure increases retry delay exponentially"""
    # Arrange
    job = make_job("doc1", attempts=current_attempts)
    before = datetime.utcnow()

    # Act
    await ingester._handle_failure(job)
    after = datetime.utcnow()

    # Assert
    assert job.attempts == current_attempts + 1
    assert job.status == JobStatus.PENDING
    assert before + timedelta(seconds=expected_retry_seconds) <= job.retry_after <= after + timedelta(seconds=expected_retry_seconds)


@pytest.mark.asyncio
async def test_max_attempts_marks_job_failed(ingester):
    """After 3 failed attempts, job is marked as failed"""
    # Arrange
    job = make_job("doc1", attempts=2)
    job.save = ingester._gemini_client._mock_async_func

    # Act
    await ingester._handle_failure(job)

    # Assert
    assert job.attempts == 3
    assert job.status == JobStatus.FAILED


@pytest.mark.asyncio
async def test_one_failing_job_does_not_stop_batch(ingester, mocker):
    """When one job fails, other jobs in the batch continue processing"""
    # Arrange
    job1, job2 = make_job("doc1"), make_job("doc2")
    job1.save = mocker.AsyncMock()
    job2.save = mocker.AsyncMock()

    pdf1 = make_pdf_info("http://example.com/1.pdf", "Doc1")
    pdf2 = make_pdf_info("http://example.com/2.pdf", "Doc2")

    ingest_count = [0]

    async def mock_ingest(pdf_info):
        ingest_count[0] += 1
        if ingest_count[0] == 1:
            raise Exception("Simulated failure")

    mocker.patch("ingester.Job.find").return_value.__aiter__.return_value = [job1, job2]
    mocker.patch("ingester.PdfInfo.get", side_effect=[pdf1, pdf2])
    ingester.ingest = mock_ingest

    # Act
    await ingester.poll_pending_jobs()

    # Assert
    assert ingest_count[0] == 2


@pytest.mark.asyncio
async def test_successful_ingest_marks_job_and_document_completed(ingester, mocker):
    """After successful processing, job and document status are updated"""
    # Arrange
    job = make_job("doc1")
    job.save = mocker.AsyncMock()
    pdf = make_pdf_info("http://example.com/test.pdf")
    pdf.save = mocker.AsyncMock()

    mocker.patch("ingester.Job.find").return_value.__aiter__.return_value = [job]
    mocker.patch("ingester.PdfInfo.get", return_value=pdf)
    mocker.patch.object(ingester, "_get_pdf_chunks_from_url", new_callable=mocker.AsyncMock, return_value=["chunk1", "chunk2"])
    mocker.patch.object(ingester._gemini_client, "embed_chunks", return_value=[[0.1] * 768, [0.2] * 768])
    ingester._db.__getitem__ = mocker.MagicMock(return_value=mocker.AsyncMock())

    # Act
    await ingester.poll_pending_jobs()

    # Assert
    assert job.status == JobStatus.COMPLETED
    assert pdf.status == PdfInfoStatus.INDEXED


@pytest.mark.asyncio
async def test_backoff_window_prevents_early_retry(ingester, mocker):
    """Jobs waiting in backoff window are not processed until retry time passes"""
    # Arrange
    now = datetime.utcnow()
    job = make_job("doc2", retry_after=now - timedelta(seconds=1))
    job.save = mocker.AsyncMock()
    pdf = make_pdf_info("http://example.com/test.pdf")
    pdf.save = mocker.AsyncMock()

    ingest_count = [0]

    async def mock_ingest(pdf_info):
        ingest_count[0] += 1

    mocker.patch("ingester.Job.find").return_value.__aiter__.return_value = [job]
    mocker.patch("ingester.PdfInfo.get", return_value=pdf)
    ingester.ingest = mock_ingest

    # Act
    await ingester.poll_pending_jobs()

    # Assert
    assert ingest_count[0] == 1
