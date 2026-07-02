namespace FormulaChatApi.Clients;

public interface IAnswerClient
{
    Task<string?> GenerateAnswerAsync(string question, string context, bool docFound);
}
