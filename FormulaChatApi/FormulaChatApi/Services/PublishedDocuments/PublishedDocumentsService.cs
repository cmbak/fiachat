using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using FormulaChatApi.Services.Interfaces;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace FormulaChatApi.Services;

public class PublishedDocumentsService : IPublishedDocumentsService
{
    private const int ChunkSize = 400;
    private const int Overlap = 20;
    private readonly HttpClient _httpClient;
    private readonly IUrlValidationService _urlValidation;

    public PublishedDocumentsService(HttpClient httpClient, IUrlValidationService urlValidation)
    {
        _httpClient = httpClient;
        _urlValidation = urlValidation;
    }

    public async Task<List<string>> ExtractChunksFromUrlAsync(string pdfUrl)
    {
        if (string.IsNullOrWhiteSpace(pdfUrl))
        {
            throw new ArgumentNullException($"Url {pdfUrl} is null or empty. Please provide a valid pdf url");
        }

        if (!_urlValidation.IsValidUrl(pdfUrl))
        {
            throw new ArgumentException($"Invalid Url {pdfUrl}. Please provide a valid url");
        }
        
        await using var stream = await _httpClient.GetStreamAsync(pdfUrl);
        
        using var pdf = PdfDocument.Open(stream);
        
        var allText = new StringBuilder();
        foreach (var page in pdf.GetPages())
        {
            allText.Append(ContentOrderTextExtractor.GetText(page) + "\n");
        }
        
        var textChunks = ChunkText(allText.ToString(), ChunkSize, Overlap);

        if (textChunks.Count == 0)
        {
            // TODO change exception type
            throw new ApplicationException($"No text was chunked from {pdfUrl}");
        }

        return textChunks;
    }

    public DateTimeOffset ParseTimeToUtc(string time, string timeZone)
    {
        TimeSpan offset;
        var format = "dd.MM.yy HH:mm";
        var provider = new CultureInfo("en-GB");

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

    // From https://www.mongodb.com/docs/atlas/atlas-vector-search/rag/?embedding-model=voyage&language-no-interface=csharp&llm=openai
    public List<string> ChunkText(string text, int chunkSize, int overlap)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentNullException($"Text {text} is null or empty. Please provide text to chunk");
        }

        if (chunkSize == overlap)
        {
            throw new ArgumentException($"Chunk size {chunkSize} and overlap {overlap} cannot be the same");
        }
        
        var chunks = new List<string>();
        var start = 0;
        var textLength = text.Length;
        
        while (start < textLength)
        {
            var end = start + chunkSize;
            
            if (end > textLength)
            {
                end = textLength;
            }
            
            var chunk = text.Substring(start, end - start);
            chunks.Add(chunk);
            
            // Increment starting point, considering the overlap
            start += chunkSize - overlap;
            if (start >= textLength) break;
        }
        return chunks;
    }
}
