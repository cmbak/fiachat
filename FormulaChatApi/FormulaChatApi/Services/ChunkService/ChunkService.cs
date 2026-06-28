using FormulaChatApi.Models;
using FormulaChatApi.Services.ChunkRepository;
using MongoDB.Driver;

namespace FormulaChatApi.Services.ChunkService;

public class ChunkService(IChunkRepository chunkRepository) : IChunkService
{
    public async Task AddDocumentsAsync(Dictionary<string, float[]> embeddings, DateTimeOffset publishTime)
    {
        if (embeddings.Count == 0)
        {
            throw new ArgumentException("Cannot insert document with no embeddings");
        }
        
        var documents = embeddings.Select(
            embedding => new Chunk
            (
                embedding.Key, 
                embedding.Value,
                publishTime
            ))
            .ToList();

        await chunkRepository.InsertManyAsync(documents);
    }
    
    public async Task<List<Chunk>?> PerformVectorQueryAsync(float[] vector) => 
        await chunkRepository.PerformVectorQueryAsync(vector);
}