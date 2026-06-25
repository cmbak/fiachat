import pytest
import asyncio
from unittest.mock import AsyncMock, MagicMock


@pytest.fixture(scope="session")
def event_loop():
    """Create an instance of the default event loop for the test session."""
    loop = asyncio.get_event_loop_policy().new_event_loop()
    yield loop
    loop.close()


@pytest.fixture
def mock_gemini_client(mocker):
    """Mock GeminiClient for testing."""
    mock = mocker.MagicMock()
    mock.embed_chunks = mocker.MagicMock(return_value=[[0.1] * 768 for _ in range(3)])
    return mock


@pytest.fixture
def mock_db(mocker):
    """Mock database connection for testing."""
    return mocker.MagicMock()


@pytest.fixture
def mock_job_repo(mocker):
    """Fixture for mocked JobRepository."""
    mock = mocker.AsyncMock()
    return mock


@pytest.fixture
def mock_pdf_repo(mocker):
    """Fixture for mocked PdfInfoRepository."""
    mock = mocker.AsyncMock()
    return mock
