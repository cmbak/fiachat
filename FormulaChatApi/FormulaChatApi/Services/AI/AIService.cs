using FormulaChatApi.Clients;
using FormulaChatApi.Services.VectorService;
using MongoDB.Bson;

namespace FormulaChatApi.Services.AI;

public class AiService(IEmbeddingClient embeddingClient, IVectorService vectorService, ILogger<AiService> logger)
    : IAiService
{
    public async Task<Dictionary<string, float[]>> GetEmbeddingsAsync(List<string> texts, DateTimeOffset publishTime)
    {
        Dictionary<string, float[]> documentData = [];

        try
        {
            var embeddingResponse = await embeddingClient.GetEmbeddingResponseAsync(texts);
            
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
        logger.LogInformation("Generating answer for question: {Question}", question);
        
        var questionEmbedding = await embeddingClient.GenerateQuestionEmbeddingAsync(question);
        var retrievedDocs = await vectorService.PerformVectorQueryAsync(questionEmbedding);

        if (retrievedDocs == null || retrievedDocs.Count == 0)
        {
            return "There is no historical precedence for that."; // TODO hyrbid knowledge
        }
        
        var retrievedDocsText = GetTextFromDocs(retrievedDocs);
        var response = await embeddingClient.GenerateAnswerAsync(question, retrievedDocsText);
        
        return response ?? throw new ApplicationException("No response from AI client");
    }

    private string GetTextFromDocs(List<BsonDocument> docs) =>
        string.Join("\n\n---\n\n", docs
            .Select(doc => doc.GetValue("text", "").AsString));
}
