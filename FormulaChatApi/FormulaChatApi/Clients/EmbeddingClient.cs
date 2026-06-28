using FormulaChatApi.Models;
using FormulaChatApi.Models.EmbeddingRequest;
using Google.GenAI;
using System.Text.Json;

namespace FormulaChatApi.Clients;

public class EmbeddingClient(IHttpClientFactory httpClientFactory, ILogger<EmbeddingClient> logger)
    : IEmbeddingClient
{
    private const int OutputDimensionality = 768;
    private const string EmbeddingModel = "gemini-embedding-2";

    public async Task<float[]> GenerateQuestionEmbeddingAsync(string question)
    {
        logger.LogInformation("Generating question embedding: {Question}", question);
        
        using var client = httpClientFactory.CreateClient("EmbeddingClient");
        
        logger.LogInformation("created http client");
        
        var uri = $"./{EmbeddingModel}:embedContent";
        var prompt = $"task: question answering | query: {question}";

        var requestContent = new Content([new Part(prompt)]);
        
        var request = new EmbeddingRequest(requestContent, 768); // TODO from settings
        
        var requestJson = JsonSerializer.Serialize(request, new JsonSerializerOptions { WriteIndented = false });
        logger.LogInformation("Sending question embedding request to {Uri}: {RequestJson}", uri, requestJson);

        var response = await client.PostAsJsonAsync(uri, request);

        if (!response.IsSuccessStatusCode)
        {
            throw new ApplicationException(response.ToString());
        }

        logger.LogInformation(await response.Content.ReadAsStringAsync());
        var content = await response.Content.ReadFromJsonAsync<EmbeddingResponse>();
        return content?.Embedding.Values.ToArray() ?? throw new InvalidOperationException("Response content is empty");
    }
    
    public async Task<string?> GenerateAnswerAsync(string question, string context)
    {
        await using var client = new Client(apiKey: "");

        var prompt = $"""
                      You are an unbiased database of historical F1 stewarding decisions.
                      Answer the following question based on the given context without making up anything.
                      Context: {context}
                      Question: {question}
                      """;
        
        var requestPayload = new { Model = "gemini-3-flash", Contents = prompt };
        var requestJson = JsonSerializer.Serialize(requestPayload, new JsonSerializerOptions { WriteIndented = false });

        var response = await client.Models.GenerateContentAsync(
            model: "gemini-3-flash", contents: prompt
        );
        
        return response.Candidates?[0].Content?.Parts?[0].Text;
    }
}