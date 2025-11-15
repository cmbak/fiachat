using FormulaChatApi.Models;

namespace FormulaChatApi.Services.Interfaces;

public interface IDocumentRepository
{
    public Task InsertManyAsync(IEnumerable<Document> documents);
}