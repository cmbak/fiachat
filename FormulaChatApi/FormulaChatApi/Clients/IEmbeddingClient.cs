namespace FormulaChatApi.Clients;

public interface IEmbeddingClient
{
    Task<float[]> GenerateQuestionEmbeddingAsync(string question);
}
