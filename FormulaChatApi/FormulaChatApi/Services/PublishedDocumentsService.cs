using System.Globalization;
using FormulaChatApi.Services.Interfaces;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace FormulaChatApi.Services;

public class PublishedDocumentsService : IPublishedDocumentsService
{
    private HttpClient _httpClient;

    public PublishedDocumentsService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<string> ExtractTextFromUrlAsync(string pdfUrl)
    {
        var allText = new List<string>();

        using var stream = await _httpClient.GetStreamAsync(pdfUrl);
        using var pdf = PdfDocument.Open(stream);
        
        foreach (Page page in pdf.GetPages())
        {
            allText.Add(ContentOrderTextExtractor.GetText(page));
        }

        return String.Join('\n', allText);
    }

    public DateTimeOffset ParseTimeToUtc(string time, string timeZone)
    {
        TimeSpan offset;
        string format = "dd.MM.yy HH:mm";
        CultureInfo provider = new CultureInfo("en-GB");

        var dateTime = DateTime.ParseExact(time, format, provider);

        if (timeZone == "CET")
        {
            offset = TimeSpan.FromHours(1);
        }
        else
        {
            throw new FormatException($"Unknown time zone {timeZone}");
        }

        return new DateTimeOffset(dateTime, offset);
    }
}
