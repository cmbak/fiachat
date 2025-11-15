namespace FormulaChatApi.Models;

public record Document (string Text, float[] Embedding, DateTimeOffset PublishTime);