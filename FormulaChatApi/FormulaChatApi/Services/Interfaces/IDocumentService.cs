namespace FormulaChatApi.Services.Interfaces;

public interface IDocumentService
{
    public Task AddDocumentsAsync(Dictionary<string, float[]> embeddings, DateTimeOffset publishTime);
}