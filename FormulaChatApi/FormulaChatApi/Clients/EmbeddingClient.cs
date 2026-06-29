using FormulaChatApi.Models;
using FormulaChatApi.Models.EmbeddingRequest;
using Google.GenAI;
using System.Text.Json;
using FormulaChatApi.Configuration;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;

namespace FormulaChatApi.Clients;

public class EmbeddingClient(IHttpClientFactory httpClientFactory, ILogger<EmbeddingClient> logger, IOptions<GeminiConfiguration> geminiConfiguration)
    : IEmbeddingClient
{
    private const int OutputDimensionality = 768;
    private const string EmbeddingModel = "gemini-embedding-2";

    public async Task<float[]> GenerateQuestionEmbeddingAsync(string question)
    {
        logger.LogInformation("Generating question embedding: {Question}", question);
        
        using var client = httpClientFactory.CreateClient("EmbeddingClient");
        
        var uri = $"./{EmbeddingModel}:embedContent";
        var prompt = $"task: question answering | query: {question}";

        var requestContent = new Content([new Part(prompt)]);
        
        var request = new EmbeddingRequest(requestContent, 768); // TODO from settings
        
        var requestJson = JsonSerializer.Serialize(request, new JsonSerializerOptions { WriteIndented = false });
        logger.LogInformation("Sending question embedding request to {Uri}: {RequestJson}", uri, requestJson);

        var response = await client.PostAsJsonAsync(uri, request);

        if (!response.IsSuccessStatusCode)
        {
            throw new ApplicationException(response.Content.ToString()); // TODO configure middleware or other approach
        }

        var content = await response.Content.ReadFromJsonAsync<EmbeddingResponse>();
        return content?.Embedding.Values.ToArray() ?? throw new InvalidOperationException("Response content is empty");
    }
    
    public async Task<string?> GenerateAnswerAsync(string question, string context, bool docFound)
    {
        var pipeline = new ResiliencePipelineBuilder()
            .AddRetry(new RetryStrategyOptions
            {
                ShouldHandle = new PredicateBuilder().Handle<ServerError>(),
                BackoffType = DelayBackoffType.Exponential,
                UseJitter = true,
                MaxRetryAttempts = 3,
                Delay = TimeSpan.FromSeconds(5),
            })
            .Build();
        
        try
        {
            await using var client = new Client(apiKey: geminiConfiguration.Value.ApiKey);

            var prompt = $"""
                          You are an unbiased provider of historical F1 stewarding decisions.
                          Answer the following question, giving the most weighting to the given context in your response.
                          If no relevant FIA documents have been found, prefix the answer with a short disclaimer.
                          If no relevant FIA documents have been found, then search the web and other sources for an answer.
                          You must provide some form of answer, excluding any disclaimer.
                          Context: {context}
                          Question: {question}
                          Relevant FIA Decision documents found in database: {docFound}
                          """;

            var response = await pipeline.ExecuteAsync(async _ => await client.Models.GenerateContentAsync(
                model: "gemini-3.5-flash", contents: prompt
            )); // TODO model config? e.g. gemini-3.5-flash
            
            logger.LogInformation("Finished generating response to question");

            logger.LogInformation(response.ToString());
            logger.LogInformation("that was repsonse");

            return response.Candidates?[0].Content?.Parts?[0].Text;
        }
        catch (Exception e)
        {
            logger.LogError(e.ToString());
            throw new Exception(e.Message);
        }
    }
}