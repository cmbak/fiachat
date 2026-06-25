from google import genai
from google.genai import types

EMBEDDING_DIMENSIONS = 768
EMBEDDING_MODEL = "gemini-embedding-2"
EMBEDDING_TASK_TYPE = "RETRIEVAL_DOCUMENT"


class GeminiClient:
    def __init__(self, api_key: str):
        """Initialize Gemini client with API key."""
        self._client = genai.Client(api_key=api_key)

    def embed_chunks(self, chunks: list[str]) -> list[list[float]]:
        """Generate embeddings for text chunks using Gemini."""
        response = self._client.models.embed_content(
            model=EMBEDDING_MODEL,
            contents=chunks,
            config=types.EmbedContentConfig(
                task_type=EMBEDDING_TASK_TYPE,
                output_dimensionality=EMBEDDING_DIMENSIONS
            )
        )
        return [embedding.values for embedding in response.embeddings]
