using FormulaChatApi.Models;

namespace FormulaChatApi.Services.QuestionRepository;

public interface IQuestionRepository
{
    public Task InsertAsync(QuestionAndAnswer question);
    public Task<QuestionAndAnswer?> GetByIdAsync(string id);
    public Task<List<QuestionAndAnswer>> GetAllAsync();
}