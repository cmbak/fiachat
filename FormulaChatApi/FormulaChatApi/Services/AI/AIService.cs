using FormulaChatApi.Clients;
using FormulaChatApi.Services.Interfaces;
using FormulaChatApi.Services.VectorService;
using MongoDB.Bson;

namespace FormulaChatApi.Services;

public class AIService : IAIService
{
    private readonly IGeminiClient _geminiClient;
    private readonly IVectorService _vectorService;

    public AIService(IGeminiClient geminiClient, IVectorService vectorService)
    {
        _geminiClient = geminiClient;
        _vectorService = vectorService;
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

    public async Task<string> GenerateAnswerAsync(string question)
    {
        var questionEmbedding = await _geminiClient.GenerateQuestionEmbeddingAsync(question);
        var retrievedDocs = await _vectorService.PerformVectorQueryAsync(questionEmbedding);

        if (retrievedDocs == null || retrievedDocs.Count == 0)
        {
            return "There is no historical precedence for that."; // TODO hyrbid knowledge
        }
        
        var retrievedDocsText = GetTextFromDocs(retrievedDocs);
        
        var response = await _geminiClient.GenerateAnswerAsync(question, retrievedDocsText);
        
        return response ?? throw new ApplicationException("No response from AI client");
    }

    private string GetTextFromDocs(List<BsonDocument> docs) =>
        string.Join("\n\n---\n\n", docs
            .Select(doc => doc.GetValue("text", "").AsString));
}
