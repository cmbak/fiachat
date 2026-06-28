using System.Text.Json.Serialization;

namespace FormulaChatApi.Models.EmbeddingRequest;

public class BatchEmbeddingRequest
{
    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;
    [JsonPropertyName("task_type")]
    public string TaskType { get; set; } = string.Empty;
    [JsonPropertyName("content")]
    public required Content Content { get; set; }
    [JsonPropertyName("output_dimensionality")]
    public int OutputDimensionality { get; set; }
}