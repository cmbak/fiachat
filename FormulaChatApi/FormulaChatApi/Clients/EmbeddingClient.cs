using System.Net;
using System.Net.Http.Json;
using FormulaChatApi.Models;
using FormulaChatApi.Models.EmbeddingRequest;
using Polly;
using Polly.Retry;

namespace FormulaChatApi.Clients;

public class EmbeddingClient(IHttpClientFactory httpClientFactory, ILogger<EmbeddingClient> logger)
    : IEmbeddingClient
{
    private const int OutputDimensionality = 768;
    private const string EmbeddingModel = "gemini-embedding-2";

    private ResiliencePipeline<HttpResponseMessage> _pipeline = DefaultPipeline;

    public EmbeddingClient(
        IHttpClientFactory httpClientFactory,
        ILogger<EmbeddingClient> logger,
        ResiliencePipeline<HttpResponseMessage> pipeline)
        : this(httpClientFactory, logger)
    {
        _pipeline = pipeline;
    }

    public async Task<float[]> GenerateQuestionEmbeddingAsync(string question)
    {
        logger.LogInformation("Generating question embedding: {Question}", question);

        using var httpClient = httpClientFactory.CreateClient("EmbeddingClient");

        var uri = $"./{EmbeddingModel}:embedContent";
        var prompt = $"task: question answering | query: {question}";
        var request = new EmbeddingRequest(new Content([new Part(prompt)]), OutputDimensionality);

        var response = await _pipeline.ExecuteAsync(async ct =>
            await httpClient.PostAsJsonAsync(uri, request, ct));

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Embedding request failed with status {response.StatusCode}",
                inner: null,
                response.StatusCode);
        }

        var content = await response.Content.ReadFromJsonAsync<EmbeddingResponse>();
        var values = content?.Embedding.Values.ToArray();
        if (values == null || values.Length == 0)
            throw new InvalidOperationException("Response content is empty");
        return values;
    }

    private static readonly ResiliencePipeline<HttpResponseMessage> DefaultPipeline =
        new ResiliencePipelineBuilder<HttpResponseMessage>()
            .AddRetry(new RetryStrategyOptions<HttpResponseMessage>
            {
                ShouldHandle = new PredicateBuilder<HttpResponseMessage>()
                    .HandleResult(r => r.StatusCode is
                        HttpStatusCode.TooManyRequests or
                        HttpStatusCode.ServiceUnavailable or
                        HttpStatusCode.BadGateway),
                BackoffType = DelayBackoffType.Exponential,
                UseJitter = true,
                MaxRetryAttempts = 3,
                Delay = TimeSpan.FromSeconds(5),
            })
            .Build();
}
