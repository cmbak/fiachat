using System.Text.Json.Serialization;

namespace FormulaChatApi.Models.EmbeddingRequest;

public record EmbeddingRequest(
    Content Content,
    [property: JsonPropertyName("output_dimensionality")] int OutputDimensionality);