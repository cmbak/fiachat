using AutoFixture;
using FormulaChatApi.Models;
using FormulaChatApi.Services;
using FormulaChatApi.Services.Interfaces;
using FormulaChatApi.Services.VectorRepository;
using FormulaChatApi.Services.VectorService;
using NSubstitute;

namespace FormulaChatApi.Tests;

public class VectorServiceTests
{
    private readonly IVectorService _documentService;
    private readonly IVectorRepository _documentRepository;

    public VectorServiceTests()
    {
        _documentRepository = Substitute.For<IVectorRepository>();
        _documentService = new VectorService(_documentRepository);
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
        var expectedDocs = embeddings.Select(embedding => new VectorDocument(
            embedding.Key,
            embedding.Value,
            time
        )).ToList();

        _documentRepository
            .Received()
            .InsertManyAsync(
                Arg.Is<List<VectorDocument>>(docs => docs.SequenceEqual(expectedDocs))
            );
    }

    [Fact]
    public async Task AddDocumentAsync_WithNoEmbeddings_ThrowsArgumentException()
    {
        // Arrange
        var time = DateTimeOffset.UtcNow;
        
        // Act/Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _documentService.AddDocumentsAsync([], time)
            );
    }
}