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

    public async Task AddDocumentsAsync(Dictionary<string, float[]> embeddings, DateTimeOffset publishTime)
    {
        if (embeddings.Count == 0)
        {
            throw new ArgumentException("Cannot insert document with no embeddings");
        }
        
        var documents = embeddings.Select(
            embedding => new Document
            (
                embedding.Key, 
                embedding.Value,
                publishTime
            ))
            .ToList();

        await _documentRepository.InsertManyAsync(documents);
    }
}