using System.Net;
using System.Text.Json;
using AwesomeAssertions;
using FormulaChatApi.Clients;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Polly;
using Polly.Retry;

namespace FormulaChatApi.Tests;

public class EmbeddingClientTests
{
    private readonly FakeHttpMessageHandler _handler;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<EmbeddingClient> _logger;

    public EmbeddingClientTests()
    {
        _handler = new FakeHttpMessageHandler();
        var httpClient = new HttpClient(_handler) { BaseAddress = new Uri("https://example.com/") };
        _httpClientFactory = Substitute.For<IHttpClientFactory>();
        _httpClientFactory.CreateClient("EmbeddingClient").Returns(httpClient);
        _logger = Substitute.For<ILogger<EmbeddingClient>>();
    }

    [Fact]
    public async Task GenerateQuestionEmbeddingAsync_SuccessfulResponse_ReturnsEmbeddingValues()
    {
        // Arrange
        var expectedValues = new[] { 0.1f, 0.2f, 0.3f };
        _handler.Content = BuildEmbeddingJson(expectedValues);
        var sut = new EmbeddingClient(_httpClientFactory, _logger);

        // Act
        var result = await sut.GenerateQuestionEmbeddingAsync("some question");

        // Assert
        result.Should().BeEquivalentTo(expectedValues);
    }

    [Fact]
    public async Task GenerateQuestionEmbeddingAsync_ValidQuestion_SendsPostWithTaskPrefixedQuestion()
    {
        // Arrange
        var question = "Who drove for Red Bull in 2022?";
        _handler.Content = BuildEmbeddingJson([0.1f]);
        var sut = new EmbeddingClient(_httpClientFactory, _logger);

        // Act
        await sut.GenerateQuestionEmbeddingAsync(question);

        // Assert
        _handler.LastRequest.Should().NotBeNull();
        _handler.LastRequest!.Method.Should().Be(HttpMethod.Post);
        var body = await _handler.LastRequest.Content!.ReadAsStringAsync(TestContext.Current.CancellationToken);
        body.Should().Contain($"task: question answering | query: {question}");
    }

    [Fact]
    public async Task GenerateQuestionEmbeddingAsync_NonTransientErrorResponse_ThrowsHttpRequestException()
    {
        // Arrange
        _handler.StatusCode = HttpStatusCode.BadRequest;
        var noRetryPipeline = new ResiliencePipelineBuilder<HttpResponseMessage>().Build();
        var sut = new EmbeddingClient(_httpClientFactory, _logger, noRetryPipeline);

        // Act
        var act = () => sut.GenerateQuestionEmbeddingAsync("question");

        // Assert
        await act.Should().ThrowAsync<HttpRequestException>();
    }

    [Theory]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    [InlineData(HttpStatusCode.BadGateway)]
    public async Task GenerateQuestionEmbeddingAsync_TransientErrorExhaustsRetries_ThrowsHttpRequestException(HttpStatusCode statusCode)
    {
        // Arrange
        _handler.StatusCode = statusCode;
        var instantRetryPipeline = BuildInstantRetryPipeline();
        var sut = new EmbeddingClient(_httpClientFactory, _logger, instantRetryPipeline);

        // Act
        var act = () => sut.GenerateQuestionEmbeddingAsync("question");

        // Assert
        await act.Should().ThrowAsync<HttpRequestException>();
        _handler.CallCount.Should().Be(4); // 1 initial + 3 retries
    }

    [Fact]
    public async Task GenerateQuestionEmbeddingAsync_EmptyEmbeddingValuesInResponse_ThrowsInvalidOperationException()
    {
        // Arrange
        _handler.Content = BuildEmbeddingJson([]);
        var sut = new EmbeddingClient(_httpClientFactory, _logger);

        // Act
        var act = () => sut.GenerateQuestionEmbeddingAsync("question");

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    private static ResiliencePipeline<HttpResponseMessage> BuildInstantRetryPipeline() =>
        new ResiliencePipelineBuilder<HttpResponseMessage>()
            .AddRetry(new RetryStrategyOptions<HttpResponseMessage>
            {
                ShouldHandle = new PredicateBuilder<HttpResponseMessage>()
                    .HandleResult(r => r.StatusCode is
                        HttpStatusCode.TooManyRequests or
                        HttpStatusCode.ServiceUnavailable or
                        HttpStatusCode.BadGateway),
                MaxRetryAttempts = 3,
                Delay = TimeSpan.Zero,
            })
            .Build();

    private static string BuildEmbeddingJson(float[] values) =>
        JsonSerializer.Serialize(new { embedding = new { values } });
}

internal class FakeHttpMessageHandler : HttpMessageHandler
{
    public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.OK;
    public string? Content { get; set; }

    public HttpRequestMessage? LastRequest { get; private set; }
    public int CallCount { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        LastRequest = request;
        CallCount++;
        var response = new HttpResponseMessage(StatusCode);
        if (Content is not null)
            response.Content = new StringContent(Content);
        return Task.FromResult(response);
    }
}
