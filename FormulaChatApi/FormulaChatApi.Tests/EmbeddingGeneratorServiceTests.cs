using AutoFixture;
using FormulaChatApi.Services;
using FormulaChatApi.Services.Interfaces;
using NSubstitute;

namespace FormulaChatApi.Tests;

public class EmbeddingGeneratorServiceTests
{
    private IEmbeddingGeneratorService _embeddingGeneratorService;
    private IDocumentService _documentService;
    private IAIService _aiService;

    public EmbeddingGeneratorServiceTests()
    {
        _aiService = Substitute.For<IAIService>();
        _documentService = Substitute.For<IDocumentService>();
        _embeddingGeneratorService = new EmbeddingGeneratorService(_aiService, _documentService);
    }
    
    [Fact]
    public async Task GenerateEmbeddingsAsync_WithText_InsertsDocuments()
    {
        // Arrange
        var fixture = new Fixture();
        
        var text = fixture.Create<List<string>>();
        var time = DateTimeOffset.UtcNow;
        _aiService.GetEmbeddingsAsync(text, time)
            .Returns(fixture.Create<Dictionary<string, float[]>>());
        
        // Act
        await _embeddingGeneratorService.GenerateEmbeddingsAsync(text, time);

        // Assert
        await _documentService
            .Received()
            .AddDocumentsAsync(Arg.Any<Dictionary<string, float[]>>(), time);
    }
    
    [Fact]
    public async Task GenerateEmbeddingsAsync_WithNoText_ThrowsArgumentException()
    {
        // Arrange
        var time = DateTimeOffset.UtcNow;
        
        // Act/Assert
        await Assert.ThrowsAsync<ArgumentException>(async () => 
            await _embeddingGeneratorService.GenerateEmbeddingsAsync([], time));
    }
}