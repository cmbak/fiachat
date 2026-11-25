import pytest
from ingester import Ingester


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
