import pytest
from ingester import Ingester


@pytest.fixture
def mock_gemini_client(mocker):
    """Fixture for mocked GeminiClient."""
    mock = mocker.MagicMock()
    mock.embed_chunks = mocker.MagicMock(return_value=[[0.1] * 768 for _ in range(3)])
    return mock


@pytest.fixture
def mock_db(mocker):
    """Fixture for mocked database connection."""
    return mocker.MagicMock()


@pytest.fixture
def ingester(mock_gemini_client, mock_db):
    """Fixture for Ingester with mocked dependencies."""
    return Ingester(mock_gemini_client, "vectors", mock_db)
