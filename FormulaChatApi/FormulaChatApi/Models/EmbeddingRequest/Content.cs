using System.Text.Json.Serialization;

namespace FormulaChatApi.Models.EmbeddingRequest;

public class Content
{
    [JsonPropertyName("parts")] 
    public List<Part> Parts { get; set; } = [];
}