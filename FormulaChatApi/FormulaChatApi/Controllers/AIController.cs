using FormulaChatApi.Services.QuestionService;
using FormulaChatApi.Services.VectorService;

namespace FormulaChatApi.Controllers;

using Models;
using Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/ai")]
public class AIController : ControllerBase
{
    private readonly ILogger<AIController> _logger;
    private readonly IPublishedDocumentsService _publishedDocumentsService;
    private readonly IEmbeddingGeneratorService _embeddingGeneratorService;
    private readonly IVectorService _documentService;
    private readonly IAIService _aiService;
    private readonly IQuestionService _queryService;

    public AIController(ILogger<AIController> logger, IPublishedDocumentsService publishedDocumentsService, IEmbeddingGeneratorService embeddingGeneratorService, IVectorService documentService, IAIService aiService, IQuestionService queryService)
    {
        _logger = logger;
        _publishedDocumentsService = publishedDocumentsService;
        _embeddingGeneratorService = embeddingGeneratorService;
        _documentService = documentService;
        _aiService = aiService;
        _queryService = queryService;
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

    
    // TODO rename
    [HttpPost]
    public async Task<ActionResult> Query([FromBody] Query query)
    {
        // if (string.IsNullOrWhiteSpace(query.Question))
        // {
        //     // TODO - throw!
        // }
        
        // var questionEmbedding = await _aiService.GetQuestionEmbedding(query.Question);
        
        
        var response = await _aiService.GenerateAnswerAsync(query.Question);
        await _queryService.InsertQuestionAsync(query.Question, response);
        
        return Ok(response); // TODO change
    }
}
