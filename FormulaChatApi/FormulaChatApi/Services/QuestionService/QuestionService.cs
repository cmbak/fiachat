using FormulaChatApi.Models;
using FormulaChatApi.Services.QuestionRepository;
using MongoDB.Bson;

namespace FormulaChatApi.Services.QuestionService;

public class QuestionService(IQuestionRepository queryHistoryRepository, ILogger<QuestionService> logger)
    : IQuestionService
{
    public async Task InsertQuestionAsync(string question, string answer)
    {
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

        await queryHistoryRepository.InsertAsync(queryHistory);
        logger.LogInformation("Question-answer pair successfully saved to database");
    }

    public async Task<QuestionAndAnswer?> GetQuestionByIdAsync(string id) =>
        await queryHistoryRepository.GetByIdAsync(id);

    public async Task<List<QuestionAndAnswer>> GetAllQuestionsAsync() =>
        await queryHistoryRepository.GetAllAsync();
}

