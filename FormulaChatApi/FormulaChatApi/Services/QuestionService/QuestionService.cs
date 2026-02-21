using FormulaChatApi.Models;
using FormulaChatApi.Services.QuestionRepository;
using MongoDB.Bson;

namespace FormulaChatApi.Services.QuestionService;

public class QuestionService : IQuestionService
{
    private readonly IQuestionRepository _queryHistoryRepository;

    public QuestionService(IQuestionRepository queryHistoryRepository)
    {
        _queryHistoryRepository = queryHistoryRepository;
    }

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

        await _queryHistoryRepository.InsertAsync(queryHistory);
    }

    public async Task<QuestionAndAnswer?> GetQuestionByIdAsync(string id) =>
        await _queryHistoryRepository.GetByIdAsync(id);

    public async Task<List<QuestionAndAnswer>> GetAllQuestionsAsync() =>
        await _queryHistoryRepository.GetAllAsync();
}

