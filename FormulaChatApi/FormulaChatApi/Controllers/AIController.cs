using FormulaChatApi.Services.AI;
using FormulaChatApi.Services.QuestionService;

namespace FormulaChatApi.Controllers;

using Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/ai")]
public class AIController : ControllerBase
{
    private readonly ILogger<AIController> _logger;
    private readonly IAIService _aiService;
    private readonly IQuestionService _queryService;

    public AIController(ILogger<AIController> logger, IAIService aiService, IQuestionService queryService)
    {
        _logger = logger;
        _aiService = aiService;
        _queryService = queryService;
    }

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
