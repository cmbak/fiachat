namespace FormulaChatApi.Models;

public record Chunk(string Text, float[] Embedding, DateTimeOffset PublishTime);