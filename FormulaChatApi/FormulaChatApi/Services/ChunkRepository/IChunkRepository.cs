using FormulaChatApi.Models;
using MongoDB.Driver;

namespace FormulaChatApi.Services.ChunkRepository;

public interface IChunkRepository
{
    public Task InsertManyAsync(IEnumerable<Chunk> documents);
    public Task CreateVectorIndexAsync(CreateVectorSearchIndexModel<Chunk> model);
    public Task<List<Chunk>?> PerformVectorQueryAsync(float[] vector);
}