using FormulaChatApi.Models;

namespace FormulaChatApi.Services.ChunkService;

public interface IChunkService
{
    public Task AddDocumentsAsync(Dictionary<string, float[]> embeddings, DateTimeOffset publishTime);
    public Task<string> CreateVectorIndexAsync();
    public Task<List<Chunk>?> PerformVectorQueryAsync(float[] vector);
}