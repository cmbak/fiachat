using FormulaChatApi.Clients;
using FormulaChatApi.Services.Interfaces;

namespace FormulaChatApi.Services;

public class AIService : IAIService
{
    private IGeminiClient _geminiClient;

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
            
            // TODO remove use of index
            foreach (var embeddingResult in embeddingResponse)
            {
                if (embeddingResult.Index < texts.Count)
                {
                    documentData[texts[embeddingResult.Index]] =
                        embeddingResult.Embedding.Select(embedding => (float) embedding).ToArray();
                }
            }

            return documentData;
        }
        catch (Exception e)
        {
            // TODO change exception type?
            throw new ApplicationException(e.Message);
        }
    }
}
