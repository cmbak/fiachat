using FormulaChatApi.Models;
using FormulaChatApi.Services.VectorRepository;
using MongoDB.Bson;
using MongoDB.Driver;

namespace FormulaChatApi.Services.VectorService;

public class VectorService : IVectorService
{
    private readonly IVectorRepository _vectorRepository;

    public VectorService(IVectorRepository vectorRepository)
    {
        _vectorRepository = vectorRepository;
    }

    public async Task AddDocumentsAsync(Dictionary<string, float[]> embeddings, DateTimeOffset publishTime)
    {
        if (embeddings.Count == 0)
        {
            throw new ArgumentException("Cannot insert document with no embeddings");
        }
        
        var documents = embeddings.Select(
            embedding => new VectorDocument
            (
                embedding.Key, 
                embedding.Value,
                publishTime
            ))
            .ToList();

        await _vectorRepository.InsertManyAsync(documents);
    }

    public async Task<string> CreateVectorIndexAsync()
    {
        var indexName = "vector_index";
        
        var model = new CreateVectorSearchIndexModel<VectorDocument>(
            vectorDoc => vectorDoc.Embedding,
            indexName,
            VectorSimilarity.Cosine,
            1024);

        try
        {
            await _vectorRepository.CreateVectorIndexAsync(model);
        }
        catch (Exception e)
        {
            throw new ApplicationException($"Error creating the vector index {e.Message}");
        }

        return $"{indexName} is ready for querying";
    }
    
    public async Task<List<BsonDocument>?> PerformVectorQueryAsync(float[] vector)
    {
        var vectorSearchStage = new BsonDocument
        {
            {
                "$vectorSearch",
                new BsonDocument
                {
                    { "index", "vector_index" },
                    { "path", "embedding" },
                    { "queryVector", new BsonArray(vector) },
                    { "exact", true },
                    { "limit", 5 }
                }
            }
        };

        var projectStage = new BsonDocument
        {
            {
                "$project",
                new BsonDocument()
                {
                    { "_id", 0 },
                    { "text", 1 },
                    {
                        "score",
                        new BsonDocument
                        {
                            { "$meta", "vectorSearchScore" }
                        }
                    }
                }
            }
        };

        var pipeline = new[] { vectorSearchStage, projectStage };
        return await _vectorRepository.PerformVectorQueryAsync(pipeline);
    }
}