using AutoFixture;
using FormulaChatApi.Models;
using FormulaChatApi.Services;
using FormulaChatApi.Services.ChunkRepository;
using FormulaChatApi.Services.ChunkService;
using NSubstitute;

namespace FormulaChatApi.Tests;

public class ChunkServiceTests
{
    private readonly IChunkService _documentService;
    private readonly IChunkRepository _documentRepository;

    public ChunkServiceTests()
    {
        _documentRepository = Substitute.For<IChunkRepository>();
        _documentService = new ChunkService(_documentRepository);
    }

    [Fact]
    public void AddDocumentAsync_WithEmbeddingsAndTime_InsertsDocuments()
    {
        // Arrange
        var fixture = new Fixture();

        var embeddings = fixture.Create<Dictionary<string, float[]>>();
        var time = DateTimeOffset.UtcNow;

        // Act
        _documentService.AddDocumentsAsync(embeddings, time);

        // Assert
        var expectedDocs = embeddings.Select(embedding => new Chunk(
            embedding.Key,
            embedding.Value,
            time
        )).ToList();

        _documentRepository
            .Received()
            .InsertManyAsync(
                Arg.Is<List<Chunk>>(docs => docs.SequenceEqual(expectedDocs))
            );
    }

    [Fact]
    public async Task AddDocumentAsync_WithNoEmbeddings_ThrowsArgumentException()
    {
        // Arrange
        var time = DateTimeOffset.UtcNow;
        
        // TODO separate act/assert
        
        // Act/Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _documentService.AddDocumentsAsync([], time)
            );
    }
}