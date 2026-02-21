using FormulaChatApi.Models;
using FormulaChatApi.Services.Interfaces;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace FormulaChatApi.Services;

public class VectorRepository : IVectorRepository
{
    private readonly IMongoDatabase _database;
    private readonly string _collectionName;

    public VectorRepository(IOptions<RagDbSettings> ragDbSettings)
    {
        Console.WriteLine(ragDbSettings.Value.ConnectionString);
        var mongoClient = new MongoClient(ragDbSettings.Value.ConnectionString);
        _collectionName = ragDbSettings.Value.VectorCollectionName;
        _database = mongoClient.GetDatabase(ragDbSettings.Value.DatabaseName);
    }

    public async Task InsertManyAsync(IEnumerable<VectorDocument> documents) =>
        await GetCollection().InsertManyAsync(documents);
    
    public async Task CreateVectorIndexAsync(CreateVectorSearchIndexModel<VectorDocument> model)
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

    public async Task<List<BsonDocument>?> PerformVectorQueryAsync(BsonDocument[] queryPipeline)
    {
        var res = await GetCollection().AggregateAsync<BsonDocument>(queryPipeline);
        return await res.ToListAsync();
    }

    private IMongoCollection<VectorDocument> GetCollection() =>
        _database.GetCollection<VectorDocument>(_collectionName);
}