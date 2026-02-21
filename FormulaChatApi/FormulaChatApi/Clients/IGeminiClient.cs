using FormulaChatApi.Models;
using FormulaChatApi.Models.EmbeddingRequest;

namespace FormulaChatApi.Clients;

public interface IGeminiClient
{
    public Task<List<Embedding>?> GetEmbeddingResponseAsync(List<string> texts);
    public Task<string?> GenerateAnswerAsync(string question, string context);
    public Task<float[]> GenerateQuestionEmbeddingAsync(string question);
}