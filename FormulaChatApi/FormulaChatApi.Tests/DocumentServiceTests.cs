using AutoFixture;
using FormulaChatApi.Models;
using FormulaChatApi.Models.EmbeddingRequest;
using FormulaChatApi.Services;
using FormulaChatApi.Services.Interfaces;
using NSubstitute;

namespace FormulaChatApi.Tests;

public class DocumentServiceTests
{
    private readonly IDocumentService _documentService;
    private readonly IDocumentRepository _documentRepository;

    public DocumentServiceTests()
    {
        _documentRepository = Substitute.For<IDocumentRepository>();
        _documentService = new DocumentService(_documentRepository);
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
        var expectedDocs = embeddings.Select(embedding => new Document(
            embedding.Key,
            embedding.Value,
            time
        )).ToList();

        _documentRepository
            .Received()
            .InsertManyAsync(
                Arg.Is<List<Document>>(docs => docs.SequenceEqual(expectedDocs))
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