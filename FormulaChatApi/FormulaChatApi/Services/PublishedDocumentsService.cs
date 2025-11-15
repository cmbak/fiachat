using System.Globalization;
using System.Text;
using FormulaChatApi.Services.Interfaces;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace FormulaChatApi.Services;

public class PublishedDocumentsService : IPublishedDocumentsService
{
    private const int ChunkSize = 400;
    private const int Overlap = 20;
    private readonly HttpClient _httpClient;

    public PublishedDocumentsService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<string>> ExtractChunksFromUrlAsync(string pdfUrl)
    {
        var textChunks = new List<string>();

        await using var stream = await _httpClient.GetStreamAsync(pdfUrl);
        using var pdf = PdfDocument.Open(stream);
        
        var allText = new StringBuilder();
        foreach (var page in pdf.GetPages())
        {
            allText.Append(ContentOrderTextExtractor.GetText(page) + "\n");
        }
        
        textChunks = ChunkText(allText.ToString(), ChunkSize, Overlap);

        if (textChunks.Count == 0)
        {
            // TODO change exception type
            throw new ApplicationException($"Unable to chunk PDF content from {pdfUrl}");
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
    public static List<string> ChunkText(string text, int chunkSize, int overlap)
    {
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
