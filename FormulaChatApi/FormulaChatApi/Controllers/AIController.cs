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
    private readonly IDocumentService _documentService;

    public AIController(ILogger<AIController> logger, IPublishedDocumentsService publishedDocumentsService, IEmbeddingGeneratorService embeddingGeneratorService, IDocumentService documentService)
    {
        _logger = logger;
        _publishedDocumentsService = publishedDocumentsService;
        _embeddingGeneratorService = embeddingGeneratorService;
        _documentService = documentService;
    }

    [HttpPost]
    // TODO check action return type
    public async Task<ActionResult> Create([FromBody] IList<PublishedDocument> publishedDocuments)
    {
        foreach (var document in publishedDocuments)
        {
            var chunkedText = await _publishedDocumentsService.ExtractChunksFromUrlAsync(document.Link);
            var utcPublishTime = _publishedDocumentsService.ParseTimeToUtc(document.PublishTime, document.PublishTimeZone);
            var embeddings = await _embeddingGeneratorService.GenerateEmbeddingsAsync(chunkedText, utcPublishTime);
            await _documentService.AddDocumentsAsync(embeddings, utcPublishTime);
        }

        return Created();
    }
}
