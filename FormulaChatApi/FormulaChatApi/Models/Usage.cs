using System.Text.Json.Serialization;

namespace FormulaChatApi.Models;

public class Usage
{
    [JsonPropertyName("total_tokens")]
    public int TotalTokens { get; set; }
}
