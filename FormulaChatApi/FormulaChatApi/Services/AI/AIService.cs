using FormulaChatApi.Clients;
using FormulaChatApi.Models;
using FormulaChatApi.Services.ChunkService;
using Google.GenAI;
using Polly;
using Polly.Retry;

namespace FormulaChatApi.Services.AI;

public class AiService(IEmbeddingClient embeddingClient, IChunkService chunkService, ILogger<AiService> logger)
    : IAiService
{
    public async Task<string> GenerateAnswerAsync(string question)
    {
        logger.LogInformation("Generating answer for question: {Question}", question);
        
        var questionEmbedding = await embeddingClient.GenerateQuestionEmbeddingAsync(question);
        var retrievedDocs = await chunkService.PerformVectorQueryAsync(questionEmbedding);

        if (retrievedDocs == null)
        {
            throw new Exception($"Error performing vector query: {nameof(retrievedDocs)} is null"); // TODO change type
        }
        
        var retrievedDocsText = GetTextFromDocs(retrievedDocs);

        // TODO hybrid knowledge
        
        var response = await embeddingClient.GenerateAnswerAsync(question, retrievedDocsText, retrievedDocs.Count > 0);
        
        return response ?? throw new ApplicationException("No response from AI client");
    }

    private string GetTextFromDocs(List<Chunk> docs) =>
        string.Join("\n\n---\n\n", docs.Select(doc => doc.Text));
}
