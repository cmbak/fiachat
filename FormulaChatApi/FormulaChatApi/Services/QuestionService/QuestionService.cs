using FormulaChatApi.Models;
using FormulaChatApi.Services.QuestionRepository;
using MongoDB.Bson;

namespace FormulaChatApi.Services.QuestionService;

public class QuestionService : IQuestionService
{
    private readonly IQuestionRepository _queryHistoryRepository;
    private readonly ILogger<QuestionService> _logger;

    public QuestionService(IQuestionRepository queryHistoryRepository, ILogger<QuestionService> logger)
    {
        _queryHistoryRepository = queryHistoryRepository;
        _logger = logger;
    }

    public async Task InsertQuestionAsync(string question, string answer)
    {
        _logger.LogInformation("Inserting question-answer pair into history");
        
        if (string.IsNullOrWhiteSpace(question))
        {
            throw new ArgumentException("Question cannot be null or empty");
        }

        if (string.IsNullOrWhiteSpace(answer))
        {
            throw new ArgumentException("Answer cannot be null or empty");
        }

        var queryHistory = new QuestionAndAnswer {
            Question = question,
            Answer = answer,
            CreatedAt = DateTimeOffset.UtcNow
        };

        await _queryHistoryRepository.InsertAsync(queryHistory);
        _logger.LogInformation("Question-answer pair successfully saved to database");
    }

    public async Task<QuestionAndAnswer?> GetQuestionByIdAsync(string id) =>
        await _queryHistoryRepository.GetByIdAsync(id);

    public async Task<List<QuestionAndAnswer>> GetAllQuestionsAsync() =>
        await _queryHistoryRepository.GetAllAsync();
}

