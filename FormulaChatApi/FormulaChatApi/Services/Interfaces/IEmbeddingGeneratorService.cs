namespace FormulaChatApi.Services.Interfaces;

public interface IEmbeddingGeneratorService
{
    public Task<Dictionary<string, float[]>> GenerateEmbeddingsAsync(List<string> textChunks, DateTimeOffset time);
}