from datetime import datetime
from models.job_status import JobStatus
from models.pdf_info_status import PdfInfoStatus


def make_job(mocker, doc_id, attempts=0, retry_after=None):
    """Create a mock Job object for testing."""
    job = mocker.MagicMock()
    job.id = doc_id
    job.document_id = doc_id
    job.status = JobStatus.PENDING
    job.attempts = attempts
    job.retry_after = retry_after or datetime.min
    job.set = mocker.AsyncMock()
    return job


def make_pdf_info(mocker, url: str, title: str = "Test", status: PdfInfoStatus = PdfInfoStatus.PENDING_INDEXING):
    """Create a mock PdfInfo object for testing."""
    pdf = mocker.MagicMock()
    pdf.id = url
    pdf.url = url
    pdf.title = title
    pdf.publish_date = "2026-01-01T00:00:00"
    pdf.status = status
    pdf.set = mocker.AsyncMock()
    return pdf


def set_job_repo_find(mock_job_repo, mocker, return_value):
    """Helper to set mock_job_repo.find() with return value."""
    mock_job_repo.find = mocker.AsyncMock(return_value=return_value)


def set_job_repo_update(mock_job_repo, mocker):
    """Helper to set mock_job_repo.update() as AsyncMock."""
    mock_job_repo.update = mocker.AsyncMock()


def set_pdf_repo_get(mock_pdf_repo, mocker, return_value):
    """Helper to set mock_pdf_repo.get() with return value."""
    mock_pdf_repo.get = mocker.AsyncMock(return_value=return_value)


def set_pdf_repo_update(mock_pdf_repo, mocker):
    """Helper to set mock_pdf_repo.update() as AsyncMock."""
    mock_pdf_repo.update = mocker.AsyncMock()
