namespace FormulaChatApi.Controllers;

using System.Globalization;
using FormulaChatApi.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/ai")]
public class AIController : ControllerBase
{
    private readonly ILogger<AIController> _logger;

    public AIController(ILogger<AIController> logger)
    {
        _logger = logger;
    }

    [HttpPost]
    public void Create([FromBody] IList<PublishedDocument> publishedDocuments)
    {
        foreach (var document in publishedDocuments)
        {
            // TODO Get pdf from link

            var utcPublishTime = ParseTimeToUtc(document.PublishTime, document.PublishTimeZone);
        }
    }

    private DateTimeOffset ParseTimeToUtc(string time, string timeZone)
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
