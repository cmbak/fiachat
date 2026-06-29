namespace FormulaChatApi.Clients;

public interface IEmbeddingClient
{
    public Task<string?> GenerateAnswerAsync(string question, string context, bool docFound);
    public Task<float[]> GenerateQuestionEmbeddingAsync(string question);
}