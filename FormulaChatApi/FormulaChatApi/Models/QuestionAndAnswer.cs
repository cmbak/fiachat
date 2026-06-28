using MongoDB.Bson;

namespace FormulaChatApi.Models;

public class QuestionAndAnswer
{
    public ObjectId Id { get; set; }
    public string Question { get; set; }
    public string Answer { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

