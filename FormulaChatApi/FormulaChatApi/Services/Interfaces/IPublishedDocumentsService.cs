namespace FormulaChatApi.Services.Interfaces;

public interface IPublishedDocumentsService
{
    public Task<string> ExtractTextFromUrlAsync(string pdfUrl);
    public DateTimeOffset ParseTimeToUtc(string time, string timeZone);
}