namespace FormulaChatApi.Services.AI;

public interface IAiService
{
    public Task<string> GenerateAnswerAsync(string question);
}
