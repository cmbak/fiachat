using FormulaChatApi.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace FormulaChatApi.Services.ChunkRepository;

public class ChunkRepository : IChunkRepository
{
    private readonly IMongoDatabase _database;
    private readonly string _collectionName;

    public ChunkRepository(IOptions<RagDbSettings> ragDbSettings)
    {
        var mongoClient = new MongoClient(ragDbSettings.Value.ConnectionString);
        _collectionName = ragDbSettings.Value.VectorCollectionName;
        _database = mongoClient.GetDatabase(ragDbSettings.Value.DatabaseName);
    }

    public async Task InsertManyAsync(IEnumerable<Chunk> documents) =>
        await GetCollection().InsertManyAsync(documents);
    
    public async Task CreateVectorIndexAsync(CreateVectorSearchIndexModel<Chunk> model)
    {
        var searchIndexes = GetCollection().SearchIndexes;
        await searchIndexes.CreateOneAsync(model);
        
        // TODO change console => logging
        Console.WriteLine($"New search index {model.Name} being created");
        Console.WriteLine("Polling to check if index created...");

        var queryable = false;
        while (!queryable)
        {
            var indexes = await searchIndexes.ListAsync();

            foreach (var index in indexes.ToEnumerable())
            {
                if (index["name"] == model.Name)
                {
                    queryable = index["queryable"].AsBoolean;
                }
            }

            if (!queryable)
            {
                Thread.Sleep(5000);
            }
        }
        Console.WriteLine("index created");
    }

    public async Task<List<Chunk>?> PerformVectorQueryAsync(float[] vector)
    {
        var limit = 5;
        
        var vectorSearchOptions = new VectorSearchOptions<Chunk>
        {
            IndexName = "vector_index",
            NumberOfCandidates = 10
        };

        return await GetCollection()
            .Aggregate()
            .VectorSearch(v => v.Embedding, vector, limit, vectorSearchOptions)
            .ToListAsync();
    }

    private IMongoCollection<Chunk> GetCollection() =>
        _database.GetCollection<Chunk>(_collectionName);
}