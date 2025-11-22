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
    private readonly IEmbeddingGeneratorService _embeddingGeneratorService;

    public AIController(ILogger<AIController> logger, IPublishedDocumentsService publishedDocumentsService, IEmbeddingGeneratorService embeddingGeneratorService)
    {
        _logger = logger;
        _publishedDocumentsService = publishedDocumentsService;
        _embeddingGeneratorService = embeddingGeneratorService;
    }

    [HttpPost]
    // TODO check action return type
    public async Task<ActionResult> Create([FromBody] IList<PublishedDocument> publishedDocuments)
    {
        foreach (var document in publishedDocuments)
        {
            var chunkedText = await _publishedDocumentsService.ExtractChunksFromUrlAsync(document.Link);
            var utcPublishTime = _publishedDocumentsService.ParseTimeToUtc(document.PublishTime, document.PublishTimeZone);
            await _embeddingGeneratorService.GenerateEmbeddingsAsync(chunkedText, utcPublishTime); 
        }

        return Created();
    }
}
