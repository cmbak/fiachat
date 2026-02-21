using System.ComponentModel;

namespace FormulaChatApi.Services.Interfaces;

public interface IPublishedDocumentsService
{
    public Task<List<string>> ExtractChunksFromUrlAsync(string pdfUrl);
    public DateTimeOffset ParseTimeToUtc(string time, string timeZone);
    public List<string> ChunkText(string text, int chunkSize, int overlap);
}