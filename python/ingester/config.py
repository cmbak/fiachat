import os


class Config:
    @staticmethod
    def get_mongodb_connection_string() -> str:
        """Get MongoDB connection string from environment."""
        value = os.environ.get("MONGODB_CONNECTION_STRING")
        if value is None:
            raise ValueError("Missing required environment variable: MONGODB_CONNECTION_STRING")
        return value

    @staticmethod
    def get_mongodb_database_name() -> str:
        """Get MongoDB database name from environment."""
        value = os.environ.get("MONGODB_DATABASE_NAME")
        if value is None:
            raise ValueError("Missing required environment variable: MONGODB_DATABASE_NAME")
        return value

    @staticmethod
    def get_mongodb_vector_collection_name() -> str:
        """Get MongoDB vector collection name from environment."""
        value = os.environ.get("MONGODB_VECTOR_COLLECTION_NAME")
        if value is None:
            raise ValueError("Missing required environment variable: MONGODB_VECTOR_COLLECTION_NAME")
        return value

    @staticmethod
    def get_gemini_api_key() -> str:
        """Get Gemini API key from environment."""
        value = os.environ.get("GEMINI_API_KEY")
        if value is None:
            raise ValueError("Missing required environment variable: GEMINI_API_KEY")
        return value
