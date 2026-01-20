using System.Text.Json.Serialization;

namespace FormulaChatApi.Models.EmbeddingRequest;

public class Part
{
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;
}