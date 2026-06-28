using FormulaChatApi.Models;
using FormulaChatApi.Models.EmbeddingRequest;
using Google.GenAI;
using System.Text.Json;

namespace FormulaChatApi.Clients;

public class EmbeddingClient : IEmbeddingClient
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<EmbeddingClient> _logger;
    private const int OutputDimensionality = 768;
    private const string EmbeddingModel = "gemini-embedding-2";

    public EmbeddingClient(IHttpClientFactory httpClientFactory, ILogger<EmbeddingClient> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<List<Embedding>?> GetEmbeddingResponseAsync(List<string> textChunks)
    {
        using var client = _httpClientFactory.CreateClient("EmbeddingClient");
        var uri = $"./{EmbeddingModel}:batchEmbedContents";
        
        var requests = textChunks.Select(chunk => 
            new BatchEmbeddingRequest 
            {
                Model = $"models/{EmbeddingModel}", // config
                TaskType = TaskTypes.RetrievalDocument,
                Content = new Content
                {
                    Parts = [new Part { Text = chunk }],
                },
                OutputDimensionality = OutputDimensionality,
            })
            .ToList();

        var requestPayload = new { Requests = requests };
        var requestJson = JsonSerializer.Serialize(requestPayload, new JsonSerializerOptions { WriteIndented = false });
        _logger.LogInformation("Sending batch embedding request to {Uri}: {RequestJson}", uri, requestJson);

        var response = await client.PostAsJsonAsync(uri, requestPayload);

        if (!response.IsSuccessStatusCode)
        {
            throw new ApplicationException(response.ToString());
        }
        
        var content = await response.Content.ReadFromJsonAsync<BatchEmbeddingResponse>();
        
        return content?.Embeddings;
    }

    public async Task<float[]> GenerateQuestionEmbeddingAsync(string question)
    {
        using var client = _httpClientFactory.CreateClient("EmbeddingClient");
        var uri = $"./{EmbeddingModel}:embedContent";
        var prompt = $"task: question answering | query: {question}";

        var request = new BatchEmbeddingRequest
            {
                Model = $"models/{EmbeddingModel}", // config
                // TaskType = TaskTypes.QuestionAnswering,
                Content = new Content
                {
                    Parts = [new Part { Text = prompt }],
                },
                OutputDimensionality = OutputDimensionality,
            };
        
        var requestJson = JsonSerializer.Serialize(request, new JsonSerializerOptions { WriteIndented = false });
        _logger.LogInformation("Sending question embedding request to {Uri}: {RequestJson}", uri, requestJson);

        var response = await client.PostAsJsonAsync(uri, request);

        if (!response.IsSuccessStatusCode)
        {
            throw new ApplicationException(response.ToString());
        }

        var content = await response.Content.ReadFromJsonAsync<Embedding>();
        return content?.Values?.ToArray() ?? throw new InvalidOperationException("Response content is empty");
    }
    
    public async Task<string?> GenerateAnswerAsync(string question, string context)
    {
        // TODO check
        await using var client = new Client(apiKey: "");

        var prompt = $"""
                      You are an unbiased database of historical F1 stewarding decisions.
                      Answer the following question based on the given context without making up anything.
                      Context: {context}
                      Question: {question}
                      """;
        
        var requestPayload = new { Model = "gemini-3-flash", Contents = prompt };
        var requestJson = JsonSerializer.Serialize(requestPayload, new JsonSerializerOptions { WriteIndented = false });
        _logger.LogInformation("Sending answer generation request to Gemini API: {RequestJson}", requestJson);

        var response = await client.Models.GenerateContentAsync(
            model: "gemini-3-flash", contents: prompt
        );
        
        Console.WriteLine(response);
        return response.Candidates?[0].Content?.Parts?[0].Text;
    }
}