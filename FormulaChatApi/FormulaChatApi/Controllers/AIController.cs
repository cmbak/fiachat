using FormulaChatApi.Services.AI;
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
    [Route("create")]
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
    /// <summary>
    /// Adds a query
    /// </summary>
    /// <param name="query"></param>
    /// <returns></returns>
    [HttpPost]
    [Route("query")]
    public async Task<ActionResult> Query([FromBody] Query query)
    {
        _logger.LogInformation("Query received: {Question}", query.Question);
        
        var response = await _aiService.GenerateAnswerAsync(query.Question);
        _logger.LogInformation("Answer generated: {Answer}", response);
        
        await _queryService.InsertQuestionAsync(query.Question, response);
        _logger.LogInformation("Question-answer pair saved to history");
        
        _logger.LogInformation("Query processing completed successfully");
        return Ok(response);
    }
}
