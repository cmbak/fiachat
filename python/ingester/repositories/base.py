from typing import Any, Dict, Generic, List, Optional, TypeVar

from beanie import PydanticObjectId

T = TypeVar('T')


class BaseRepository(Generic[T]):
    """Base repository providing generic CRUD operations for Beanie models."""

    def __init__(self, db: Any) -> None:
        """Initialize repository with database connection."""
        self.db = db
        self.model: type[T] = None

    async def get(self, id: PydanticObjectId) -> Optional[T]:
        """Fetch a document by ID using Beanie."""
        return await self.model.get(id)

    async def find(self, filters: Dict[str, Any]) -> List[T]:
        """Find all documents matching Beanie query filters."""
        return await self.model.find(filters).to_list()

    async def update(self, id: str, data: Dict[str, Any]) -> T:
        """Update document fields and persist to MongoDB."""
        doc = await self.model.get(id)
        for key, value in data.items():
            setattr(doc, key, value)
        await doc.save()
        return doc

    async def create(self, data: Dict[str, Any]) -> T:
        """Create and persist a new document."""
        doc = self.model(**data)
        await doc.save()
        return doc
