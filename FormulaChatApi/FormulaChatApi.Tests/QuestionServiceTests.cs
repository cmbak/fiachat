using AutoFixture;
using FluentAssertions;
using FormulaChatApi.Models;
using FormulaChatApi.Services.QuestionRepository;
using FormulaChatApi.Services.QuestionService;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace FormulaChatApi.Tests;

public class QuestionServiceTests
{
    private readonly IQuestionService _questionService;
    private readonly IQuestionRepository _questionRepository;
    private readonly ILogger<QuestionService> _logger;

    public QuestionServiceTests()
    {
        _questionRepository = Substitute.For<IQuestionRepository>();
        _logger = Substitute.For<ILogger<QuestionService>>();
        _questionService = new QuestionService(_questionRepository, _logger);
    }

    [Fact]
    public async Task InsertQueryHistoryAsync_WithValidQuestionAndAnswer_InsertsSuccessfully()
    {
        // Arrange
        var question = "What is the capital of France?";
        var answer = "Paris";

        // Act
        await _questionService.InsertQuestionAsync(question, answer);

        // Assert
        await _questionRepository
            .Received(1)
            .InsertAsync(
                Arg.Is<QuestionAndAnswer>(q =>
                    q.Question == question &&
                    q.Answer == answer &&
                    q.CreatedAt <= DateTimeOffset.UtcNow
                )
            );
    }

    [Theory]
    [InlineData("Question", null)]
    [InlineData("Question", "")]
    [InlineData(null, "Answer")]
    [InlineData(" ", "Answer")]

    public async Task InsertQuestion_WithInvalidQuestionOrAnswer_ThrowsArgumentException(string? question, string? answer)
    {
        // Act & Assert
        var act = () => _questionService.InsertQuestionAsync(question, answer);
        await act.Should().ThrowAsync<ArgumentException>();
    }
    
    [Fact]
    public async Task GetQuestionByIdAsync_WithValidId_ReturnsQuestion()
    {
        // Arrange
        var fixture = new Fixture();
        var id = "id123";
        
        var questionAndAnswer = new QuestionAndAnswer {
            Id = id,
            Question = fixture.Create<string>(), 
            Answer = fixture.Create<string>(), 
            CreatedAt = DateTimeOffset.UtcNow
        };
        
        _questionRepository.GetByIdAsync(id).Returns(questionAndAnswer);

        // Act
        var result = await _questionService.GetQuestionByIdAsync(id);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(questionAndAnswer);
    }

    [Fact]
    public async Task GetAllQuestionsAsync_ReturnsAllQuestions()
    {
        // Arrange
        var fixture = new Fixture();
        var questions = new List<QuestionAndAnswer>
        {
            new()
            {
                Question = fixture.Create<string>(),
                Answer = fixture.Create<string>(),
                CreatedAt = DateTimeOffset.UtcNow 
            },
            new()
            {
                Question = fixture.Create<string>(),
                Answer = fixture.Create<string>(),
                CreatedAt = DateTimeOffset.UtcNow 
            },
            new()
            {
                Question = fixture.Create<string>(),
                Answer = fixture.Create<string>(),
                CreatedAt = DateTimeOffset.UtcNow 
            }
        };
        
        _questionRepository.GetAllAsync().Returns(questions);

        // Act
        var result = await _questionService.GetAllQuestionsAsync();

        // Assert
        result.Should().NotBeNullOrEmpty();
        result.Should().BeEquivalentTo(questions);
    }
}


