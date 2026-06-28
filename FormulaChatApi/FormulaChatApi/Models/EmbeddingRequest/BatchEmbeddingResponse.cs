using System.Text.Json.Serialization;

namespace FormulaChatApi.Models.EmbeddingRequest;

public class BatchEmbeddingResponse
{
    [JsonPropertyName("embeddings")]
    public List<Embedding> Embeddings { get; set; } = [];
}

