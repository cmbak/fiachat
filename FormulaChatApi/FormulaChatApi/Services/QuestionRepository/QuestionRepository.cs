using FormulaChatApi.Configuration;
using FormulaChatApi.Models;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace FormulaChatApi.Services.QuestionRepository;

public class QuestionRepository : IQuestionRepository
{
    private readonly IMongoDatabase _database;
    private readonly string _collectionName;

    public QuestionRepository(IOptions<RagDbSettings> ragDbSettings)
    {
        var mongoClient = new MongoClient(ragDbSettings.Value.ConnectionString);
        _collectionName = ragDbSettings.Value.QueryHistoryCollectionName;
        _database = mongoClient.GetDatabase(ragDbSettings.Value.DatabaseName);
    }

    public async Task InsertAsync(QuestionAndAnswer question) =>
        await GetCollection().InsertOneAsync(question);

    public async Task<QuestionAndAnswer?> GetByIdAsync(string id)
    {
        if (!ObjectId.TryParse(id, out var objectId))
        {
            throw new ArgumentException($"Invalid id: {id}");
        }
        
        var filter = Builders<QuestionAndAnswer>.Filter.Eq(q => q.Id, objectId);
        return await GetCollection().Find(filter).FirstOrDefaultAsync();
    }

    public async Task<List<QuestionAndAnswer>> GetAllAsync() =>
        await GetCollection().Find(FilterDefinition<QuestionAndAnswer>.Empty).ToListAsync();

    private IMongoCollection<QuestionAndAnswer> GetCollection() =>
        _database.GetCollection<QuestionAndAnswer>(_collectionName);
}

