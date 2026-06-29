using FormulaChatApi.Models;
using FormulaChatApi.Services.ChunkRepository;
using MongoDB.Driver;

namespace FormulaChatApi.Services.ChunkService;

public class ChunkService(IChunkRepository chunkRepository) : IChunkService
{
    public async Task<List<Chunk>?> PerformVectorQueryAsync(float[] vector) => 
        await chunkRepository.PerformVectorQueryAsync(vector);
}