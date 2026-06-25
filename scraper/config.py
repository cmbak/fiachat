import os


class Config:
    @staticmethod
    def get_mongo_uri() -> str:
        """Get MongoDB connection URI from environment."""
        value = os.environ.get("MONGO_URI")
        if value is None:
            raise ValueError("Missing required environment variable: MONGO_URI")
        return value
