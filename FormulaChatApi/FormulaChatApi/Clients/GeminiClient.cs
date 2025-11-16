using FormulaChatApi.Models.EmbeddingRequest;

namespace FormulaChatApi.Clients;

public class GeminiClient : IGeminiClient
{
    private readonly IHttpClientFactory _httpClientFactory;
    private const int OutputDimensionality = 768;
    private const string EmbeddingModel = "gemini-embedding-001";
    private const string RetrievalDocument = "RETRIEVAL_DOCUMENT";

    public GeminiClient(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<List<Embedding>?> GetEmbeddingResponseAsync(List<string> textChunks)
    {
        using var client = _httpClientFactory.CreateClient("EmbeddingClient");
        
        const string uri = $"{EmbeddingModel}:batchEmbedContents";
        
        var requests = textChunks.Select(chunk => 
            new EmbeddingRequest 
            {
                Model = $"models/{EmbeddingModel}", // config
                TaskType = RetrievalDocument,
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
            throw new ApplicationException();
        }
        
        var content = await response.Content.ReadFromJsonAsync<EmbeddingResponse>();
        
        return content?.Embeddings;
    }
}