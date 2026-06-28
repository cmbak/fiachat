using FormulaChatApi.Models;
using FormulaChatApi.Models.EmbeddingRequest;

namespace FormulaChatApi.Clients;

public interface IEmbeddingClient
{
    public Task<string?> GenerateAnswerAsync(string question, string context);
    public Task<float[]> GenerateQuestionEmbeddingAsync(string question);
}