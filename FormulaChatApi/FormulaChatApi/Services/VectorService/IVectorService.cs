using MongoDB.Bson;

namespace FormulaChatApi.Services.VectorService;

public interface IVectorService
{
    public Task AddDocumentsAsync(Dictionary<string, float[]> embeddings, DateTimeOffset publishTime);
    public Task<string> CreateVectorIndexAsync();
    public Task<List<BsonDocument>?> PerformVectorQueryAsync(float[] vector);
}