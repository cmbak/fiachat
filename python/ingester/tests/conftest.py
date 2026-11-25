import pytest
import asyncio
from unittest.mock import AsyncMock, MagicMock


@pytest.fixture(scope="session")
def event_loop():
    loop = asyncio.get_event_loop_policy().new_event_loop()
    yield loop
    loop.close()


@pytest.fixture
def mock_gemini_client(mocker):
    mock = mocker.MagicMock()
    mock.embed_chunks = mocker.MagicMock(return_value=[[0.1] * 768 for _ in range(3)])
    return mock


@pytest.fixture
def mock_db(mocker):
    return mocker.MagicMock()


@pytest.fixture
def mock_job_repo(mocker):
    mock = mocker.AsyncMock()
    return mock


@pytest.fixture
def mock_pdf_repo(mocker):
    mock = mocker.AsyncMock()
    return mock
