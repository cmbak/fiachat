using FormulaChatApi.Models;
using FormulaChatApi.Services.Interfaces;

namespace FormulaChatApi.Services;

public class DocumentService : IDocumentService
{
    private readonly IDocumentRepository _documentRepository;

    public DocumentService(IDocumentRepository documentRepository)
    {
        _documentRepository = documentRepository;
    }

    public async Task AddDocumentsAsync(Dictionary<string, float[]> embeddings)
    {
        var documents = embeddings.Select(
            embedding => new Document
            (
                embedding.Key, 
                embedding.Value,
                DateTimeOffset.Now
            ))
            .ToList();

        await _documentRepository.InsertManyAsync(documents);
    }
}