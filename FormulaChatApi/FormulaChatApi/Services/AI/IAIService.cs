namespace FormulaChatApi.Services.AI;

public interface IAIService
{
    public Task<Dictionary<string, float[]>> GetEmbeddingsAsync(List<string> text, DateTimeOffset publishTime);
    public Task<string> GenerateAnswerAsync(string question);
}
