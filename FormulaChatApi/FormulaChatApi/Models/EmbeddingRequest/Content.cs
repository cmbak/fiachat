using System.Text.Json.Serialization;

namespace FormulaChatApi.Models.EmbeddingRequest;

public record Content(List<Part> Parts);