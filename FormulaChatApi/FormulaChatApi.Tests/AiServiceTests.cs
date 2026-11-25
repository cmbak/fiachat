using AwesomeAssertions;
using FormulaChatApi.Clients;
using FormulaChatApi.Models;
using FormulaChatApi.Services.AI;
using FormulaChatApi.Services.ChunkService;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace FormulaChatApi.Tests;

public class AiServiceTests
{
    private readonly IEmbeddingClient _embeddingClient;
    private readonly IChunkService _chunkService;
    private readonly IAnswerClient _answerClient;
    private readonly AiService _sut;

    private static readonly float[] DefaultEmbedding = [0.1f, 0.2f, 0.3f];

    public AiServiceTests()
    {
        _embeddingClient = Substitute.For<IEmbeddingClient>();
        _chunkService = Substitute.For<IChunkService>();
        _answerClient = Substitute.For<IAnswerClient>();
        var logger = Substitute.For<ILogger<AiService>>();
        _sut = new AiService(_embeddingClient, _chunkService, _answerClient, logger);
    }

    [Fact]
    public async Task GenerateAnswerAsync_ValidQuestion_ReturnsAnswer()
    {
        // Arrange
        var question = "Who was penalised at Monza 2023?";
        var answer = "Carlos Sainz received a penalty.";
        var chunks = new List<Chunk> { new("Carlos Sainz was penalised.", DefaultEmbedding, DateTimeOffset.UtcNow) };
        StubDependencies(question, chunks, answer);

        // Act
        var result = await _sut.GenerateAnswerAsync(question);

        // Assert
        result.Should().Be(answer);
    }

    [Fact]
    public async Task GenerateAnswerAsync_VectorQueryReturnsNull_ThrowsInvalidOperationException()
    {
        // Arrange
        var question = "Any question";
        _embeddingClient.GenerateQuestionEmbeddingAsync(question).Returns(DefaultEmbedding);
        _chunkService.PerformVectorQueryAsync(DefaultEmbedding).Returns((List<Chunk>?)null);

        // Act
        var act = () => _sut.GenerateAnswerAsync(question);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task GenerateAnswerAsync_AnswerClientReturnsNull_ThrowsInvalidOperationException()
    {
        // Arrange
        var question = "Any question";
        StubDependencies(question, [], answer: null);

        // Act
        var act = () => _sut.GenerateAnswerAsync(question);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task GenerateAnswerAsync_ChunksReturnedWithDocFoundTrue_ReturnsAnswer()
    {
        // Arrange
        var question = "Any question";
        var answer = "An answer.";
        var chunks = new List<Chunk> { new("Some text.", DefaultEmbedding, DateTimeOffset.UtcNow) };
        StubDependencies(question, chunks, answer);

        // Act
        var result = await _sut.GenerateAnswerAsync(question);

        // Assert
        await _answerClient.Received(1).GenerateAnswerAsync(question, Arg.Any<string>(), true);
        result.Should().Be(answer);
    }

    [Fact]
    public async Task GenerateAnswerAsync_NoChunksReturnedWithDocFoundFalse_ReturnsAnswer()
    {
        // Arrange
        var question = "Any question";
        var answer = "An answer.";
        StubDependencies(question, [], answer);

        // Act
        var result = await _sut.GenerateAnswerAsync(question);

        // Assert
        await _answerClient.Received(1).GenerateAnswerAsync(question, Arg.Any<string>(), false);
        result.Should().Be(answer);
    }

    private void StubDependencies(string question, List<Chunk> chunks, string? answer = "An answer.")
    {
        _embeddingClient.GenerateQuestionEmbeddingAsync(question).Returns(DefaultEmbedding);
        _chunkService.PerformVectorQueryAsync(DefaultEmbedding).Returns(chunks);
        _answerClient.GenerateAnswerAsync(question, Arg.Any<string>(), Arg.Any<bool>()).Returns(answer);
    }
}
