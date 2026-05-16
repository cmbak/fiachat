using FormulaChatApi.Clients;
using FormulaChatApi.Services.Interfaces;
using FormulaChatApi.Services.VectorService;
using MongoDB.Bson;

namespace FormulaChatApi.Services.AI;

public class AIService : IAIService
{
    private readonly IGeminiClient _geminiClient;
    private readonly IVectorService _vectorService;
    private readonly ILogger<AIService> _logger;

    public AIService(IGeminiClient geminiClient, IVectorService vectorService, ILogger<AIService> logger)
    {
        _geminiClient = geminiClient;
        _vectorService = vectorService;
        _logger = logger;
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
        _logger.LogInformation("Generating answer for question: {Question}", question);
        
        _logger.LogInformation("Generating question embedding");
        var questionEmbedding = await _geminiClient.GenerateQuestionEmbeddingAsync(question);
        _logger.LogInformation("Question embedding generated successfully");
        
        _logger.LogInformation("Performing vector query with embedded question");
        var retrievedDocs = await _vectorService.PerformVectorQueryAsync(questionEmbedding);
        _logger.LogInformation("Vector query completed, retrieved {DocumentCount} documents", retrievedDocs?.Count ?? 0);

        if (retrievedDocs == null || retrievedDocs.Count == 0)
        {
            return "There is no historical precedence for that."; // TODO hyrbid knowledge
        }
        
        var retrievedDocsText = GetTextFromDocs(retrievedDocs);
        
        _logger.LogInformation("Generating final answer from LLM with context");
        var response = await _geminiClient.GenerateAnswerAsync(question, retrievedDocsText);
        _logger.LogInformation("Answer generated successfully: {Answer}", response);
        
        return response ?? throw new ApplicationException("No response from AI client");
    }

    private string GetTextFromDocs(List<BsonDocument> docs) =>
        string.Join("\n\n---\n\n", docs
            .Select(doc => doc.GetValue("text", "").AsString));
}
