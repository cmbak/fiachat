using System.Text.Json.Serialization;

namespace FormulaChatApi.Models;

public class EmbeddingResult
{
    [JsonPropertyName("object")]
    public string Object { get; set; } = string.Empty;

    [JsonPropertyName("embedding")]
    public List<double> Embedding { get; set; } = [];

    [JsonPropertyName("index")]
    public int Index { get; set; }
}
