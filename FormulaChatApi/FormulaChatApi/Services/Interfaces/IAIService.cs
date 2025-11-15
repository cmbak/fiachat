namespace FormulaChatApi.Services.Interfaces;

public interface IAIService
{
    public Task<Dictionary<string, float[]>> GetEmbeddings(List<string> text, DateTimeOffset publishTime);
}
