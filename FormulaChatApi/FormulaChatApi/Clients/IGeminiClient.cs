using FormulaChatApi.Models;
using FormulaChatApi.Models.EmbeddingRequest;

namespace FormulaChatApi.Clients;

public interface IGeminiClient
{
    public Task<List<Embedding>?> GetEmbeddingResponseAsync(List<string> texts);
}