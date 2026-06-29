using FormulaChatApi.Configuration;
using FormulaChatApi.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace FormulaChatApi.Services.ChunkRepository;

public class ChunkRepository : IChunkRepository
{
    private readonly IMongoDatabase _database;
    private readonly string _collectionName;
    private const int SearchLimit = 5;
    private const int SearchCandidates = 10;

    public ChunkRepository(IOptions<RagDbSettings> ragDbSettings)
    {
        var mongoClient = new MongoClient(ragDbSettings.Value.ConnectionString);
        _collectionName = ragDbSettings.Value.VectorCollectionName;
        _database = mongoClient.GetDatabase(ragDbSettings.Value.DatabaseName);
    }

    public async Task InsertManyAsync(IEnumerable<Chunk> documents) =>
        await GetCollection().InsertManyAsync(documents);

    public async Task<List<Chunk>?> PerformVectorQueryAsync(float[] vector)
    {
        var vectorSearchOptions = new VectorSearchOptions<Chunk>
        {
            IndexName = "vector_index",
            NumberOfCandidates = SearchCandidates
        };

        return await GetCollection()
            .Aggregate()
            .VectorSearch(v => v.Embedding, vector, SearchLimit, vectorSearchOptions)
            .ToListAsync();
    }

    private IMongoCollection<Chunk> GetCollection() =>
        _database.GetCollection<Chunk>(_collectionName);
}