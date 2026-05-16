using AutoFixture;
using FluentAssertions;
using FormulaChatApi.Services;
using FormulaChatApi.Services.AI;
using FormulaChatApi.Services.Interfaces;
using FormulaChatApi.Services.VectorService;
using NSubstitute;

namespace FormulaChatApi.Tests;

public class EmbeddingGeneratorServiceTests
{
    private readonly IEmbeddingGeneratorService _embeddingGeneratorService;
    private readonly IAIService _aiService;

    public EmbeddingGeneratorServiceTests()
    {
        _aiService = Substitute.For<IAIService>();
        Substitute.For<IVectorService>();
        _embeddingGeneratorService = new EmbeddingGeneratorService(_aiService);
    }
    
    [Fact]
    public async Task GenerateEmbeddingsAsync_WithText_ReturnsEmbeddings()
    {
        // Arrange
        var fixture = new Fixture();
        
        var text = fixture.Create<List<string>>();
        var time = DateTimeOffset.UtcNow;
        _aiService.GetEmbeddingsAsync(text, time)
            .Returns(fixture.Create<Dictionary<string, float[]>>());
        
        // Act
        var result = await _embeddingGeneratorService.GenerateEmbeddingsAsync(text, time);

        // Assert
        result.Should().NotBeNull();
    }
    
    [Fact]
    public async Task GenerateEmbeddingsAsync_WithNoText_ThrowsArgumentException()
    {
        // Arrange
        var time = DateTimeOffset.UtcNow;
        
        // Act
        var act = () => _embeddingGeneratorService.GenerateEmbeddingsAsync([], time);
        
        // Assert
        await act.Should().ThrowAsync<ArgumentException>();
    }
}