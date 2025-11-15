using System.Text.Json.Serialization;

namespace FormulaChatApi.Models;

public class EmbeddingResponse
{
    [JsonPropertyName("object")]
    public string Object { get; set; } = string.Empty;

    [JsonPropertyName("data")]
    public List<EmbeddingResult>? Data { get; set; }

    [JsonPropertyName("Model")]
    public string Model { get; set; } = string.Empty;

    [JsonPropertyName("Usage")]
    public Usage? Usage { get; set; }
}
