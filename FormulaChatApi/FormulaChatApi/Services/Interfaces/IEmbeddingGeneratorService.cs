namespace FormulaChatApi.Services.Interfaces;

public interface IEmbeddingGeneratorService
{
    public Task GenerateEmbeddingsAsync(List<string> textChunks, DateTimeOffset time);
}