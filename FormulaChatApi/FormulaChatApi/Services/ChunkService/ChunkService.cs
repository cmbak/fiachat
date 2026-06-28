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

    public async Task<string> CreateVectorIndexAsync()
    {
        var indexName = "vector_index";
        
        var model = new CreateVectorSearchIndexModel<Chunk>(
            vectorDoc => vectorDoc.Embedding,
            indexName,
            VectorSimilarity.Cosine,
            768); // TODO get from settings

        try
        {
            await chunkRepository.CreateVectorIndexAsync(model);
        }
        catch (Exception e)
        {
            throw new ApplicationException($"Error creating the vector index {e.Message}");
        }

        return $"{indexName} is ready for querying";
    }
    
    public async Task<List<Chunk>?> PerformVectorQueryAsync(float[] vector) => 
        await chunkRepository.PerformVectorQueryAsync(vector);
}