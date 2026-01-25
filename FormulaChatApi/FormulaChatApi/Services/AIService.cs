using FormulaChatApi.Clients;
using FormulaChatApi.Services.Interfaces;

namespace FormulaChatApi.Services;

public class AIService : IAIService
{
    private readonly IGeminiClient _geminiClient;

    public AIService(IGeminiClient geminiClient)
    {
        _geminiClient = geminiClient;
    }

    public async Task<Dictionary<string, float[]>> GetEmbeddingsAsync(List<string> texts, DateTimeOffset publishTime)
    {
        Dictionary<string, float[]> documentData = [];

        try
        {
            var embeddingResponse = await _geminiClient.GetEmbeddingResponseAsync(texts);
            
            if (embeddingResponse == null)
            {
                return documentData;
            }
            
            for (var i = 0; i < texts.Count; i++)
            {
                documentData[texts[i]] = embeddingResponse[i].Values.ToArray();
            }

            return documentData;
        }
        catch (Exception e)
        {
            // TODO change exception type?
            throw new ApplicationException(e.Message);
        }
    }

    public async Task<string> GenerateAnswerAsync(string question, string context)
    {
        var response = await _geminiClient.GenerateAnswerAsync(question, context);

        return response ?? throw new ApplicationException("No response from AI client");
    }
}
