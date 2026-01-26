namespace FormulaChatApi.Models;

public record VectorDocument (string Text, float[] Embedding, DateTimeOffset PublishTime);