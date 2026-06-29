using FormulaChatApi.Models;

namespace FormulaChatApi.Services.ChunkService;

public interface IChunkService
{
    public Task<List<Chunk>?> PerformVectorQueryAsync(float[] vector);
}