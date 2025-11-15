namespace FormulaChatApi.Controllers;

using FormulaChatApi.Models;
using FormulaChatApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/ai")]
public class AIController : ControllerBase
{
    private readonly ILogger<AIController> _logger;
    private readonly IPublishedDocumentsService _publishedDocumentsService;
    private readonly IAIService _aiService;

    public AIController(ILogger<AIController> logger, IPublishedDocumentsService publishedDocumentsService, IAIService aiService)
    {
        _logger = logger;
        _publishedDocumentsService = publishedDocumentsService;
        _aiService = aiService;
    }

    [HttpPost]
    public async Task Create([FromBody] IList<PublishedDocument> publishedDocuments)
    {
        foreach (var document in publishedDocuments)
        {
            var chunkedText = await _publishedDocumentsService.ExtractChunksFromUrlAsync(document.Link);
            var utcPublishTime = _publishedDocumentsService.ParseTimeToUtc(document.PublishTime, document.PublishTimeZone);
            var embeddedDoc = await _aiService.GetEmbeddingsAsync(chunkedText, utcPublishTime);
        }
    }
}
