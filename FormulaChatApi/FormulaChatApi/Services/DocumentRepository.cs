using FormulaChatApi.Models;
using FormulaChatApi.Services.Interfaces;
using MongoDB.Driver;

namespace FormulaChatApi.Services;

public class DocumentRepository : IDocumentRepository
{
    private readonly IMongoDatabase _database;

    public DocumentRepository(IMongoDatabase database)
    {
        _database = database;
    }

    public async Task InsertManyAsync(IEnumerable<Document> documents)
    {
        await GetCollection().InsertManyAsync(documents);
    }

    private IMongoCollection<Document> GetCollection()
    {
        _database.GetCollection<Document>("Documents");
        return _database.GetCollection<Document>("Documents");
    }
}