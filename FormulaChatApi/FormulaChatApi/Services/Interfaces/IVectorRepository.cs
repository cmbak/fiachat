using FormulaChatApi.Models;
using MongoDB.Bson;
using MongoDB.Driver;

namespace FormulaChatApi.Services.Interfaces;

public interface IVectorRepository
{
    public Task InsertManyAsync(IEnumerable<VectorDocument> documents);
    public Task CreateVectorIndexAsync(CreateVectorSearchIndexModel<VectorDocument> model);
    public Task<List<BsonDocument>?> PerformVectorQueryAsync(BsonDocument[] queryPipeline);
}