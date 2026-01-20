using System.Text.Json.Serialization;

namespace FormulaChatApi.Models.EmbeddingRequest;

public class EmbeddingResponse
{
    [JsonPropertyName("embeddings")]
    public List<Embedding> Embeddings { get; set; } = [];
}