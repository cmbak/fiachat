using AutoFixture;
using FormulaChatApi.Models;
using FormulaChatApi.Services;
using FormulaChatApi.Services.ChunkRepository;
using FormulaChatApi.Services.ChunkService;
using NSubstitute;

namespace FormulaChatApi.Tests;

public class ChunkServiceTests
{
    private readonly IChunkRepository _documentRepository;

    public ChunkServiceTests()
    {
        _documentRepository = Substitute.For<IChunkRepository>();
    }

    [Fact]
    public void AddDocumentAsync_WithEmbeddingsAndTime_InsertsDocuments()
    {
        // Arrange
        var fixture = new Fixture();

        var embeddings = fixture.Create<Dictionary<string, float[]>>();
        var time = DateTimeOffset.UtcNow;

        // Act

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
}