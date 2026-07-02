using FormulaChatApi.Configuration;
using FormulaChatApi.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace FormulaChatApi.Services.ChunkRepository;

public class ChunkRepository(IMongoDatabase database, IOptions<RagDbSettings> ragDbSettings) : IChunkRepository
{
    private const int SearchLimit = 5;
    private const int SearchCandidates = 10;

    private readonly IMongoCollection<Chunk> _collection =
        database.GetCollection<Chunk>(ragDbSettings.Value.VectorCollectionName);

    public async Task InsertManyAsync(IEnumerable<Chunk> documents) =>
        await _collection.InsertManyAsync(documents);

    public async Task<List<Chunk>?> PerformVectorQueryAsync(float[] vector)
    {
        var vectorSearchOptions = new VectorSearchOptions<Chunk>
        {
            IndexName = "vector_index",
            NumberOfCandidates = SearchCandidates
        };

        return await _collection
            .Aggregate()
            .VectorSearch(v => v.Embedding, vector, SearchLimit, vectorSearchOptions)
            .ToListAsync();
    }
}
