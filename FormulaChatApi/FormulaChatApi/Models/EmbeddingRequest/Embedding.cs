using System.Text.Json.Serialization;

namespace FormulaChatApi.Models.EmbeddingRequest;

public class Embedding
{
    [JsonPropertyName("values")]
    public List<float> Values { get; set; } = [];
}