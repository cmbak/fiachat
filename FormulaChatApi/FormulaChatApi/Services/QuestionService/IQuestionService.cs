using FormulaChatApi.Models;

namespace FormulaChatApi.Services.QuestionService;

public interface IQuestionService
{
    public Task InsertQuestionAsync(string question, string answer);
    public Task<QuestionAndAnswer?> GetQuestionByIdAsync(string id);
    public Task<List<QuestionAndAnswer>> GetAllQuestionsAsync();
}

