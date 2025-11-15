namespace FormulaChatApi.Services.Interfaces;

public interface IEmbeddingGeneratorService
{
    public Task GenerateEmbeddings(List<string> textChunks, DateTimeOffset time);
}