namespace FormulaChatApi.Services.Interfaces;

public interface IAIService
{
    public void Embed(List<string> text, DateTimeOffset publishTime);
}
