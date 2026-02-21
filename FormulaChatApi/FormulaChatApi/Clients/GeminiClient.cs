using FormulaChatApi.Models;
using FormulaChatApi.Models.EmbeddingRequest;
using Google.GenAI;

namespace FormulaChatApi.Clients;

public class GeminiClient : IGeminiClient
{
    private readonly IHttpClientFactory _httpClientFactory;
    private const int OutputDimensionality = 768;
    private const string EmbeddingModel = "gemini-embedding-001";

    public GeminiClient(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<List<Embedding>?> GetEmbeddingResponseAsync(List<string> textChunks)
    {
        using var client = _httpClientFactory.CreateClient("EmbeddingClient");
        
        const string uri = $"{EmbeddingModel}:batchEmbedContents";
        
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

        var response = await client.PostAsJsonAsync(uri, new { Requests = requests});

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
        const string uri = $"{EmbeddingModel}:embedContent";

        var request = new BatchEmbeddingRequest
            {
                Model = $"models/{EmbeddingModel}", // config
                TaskType = TaskTypes.QuestionAnswering,
                Content = new Content
                {
                    Parts = [new Part { Text = question }],
                },
                OutputDimensionality = OutputDimensionality,
            };

        var response = await client.PostAsJsonAsync(uri, new { Request = request });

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
        
        var response = await client.Models.GenerateContentAsync(
            model: "gemini-3-flash", contents: prompt
        );
        
        Console.WriteLine(response);
        return response.Candidates?[0].Content?.Parts?[0].Text;
    }
}