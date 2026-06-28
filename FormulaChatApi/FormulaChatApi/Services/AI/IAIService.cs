namespace FormulaChatApi.Services.AI;

public interface IAiService
{
    public Task<Dictionary<string, float[]>> GetEmbeddingsAsync(List<string> text, DateTimeOffset publishTime);
    public Task<string> GenerateAnswerAsync(string question);
}
