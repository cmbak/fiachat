using FormulaChatApi.Clients;
using FormulaChatApi.Models;
using FormulaChatApi.Services;
using FormulaChatApi.Services.AI;
using FormulaChatApi.Services.QuestionRepository;
using FormulaChatApi.Services.QuestionService;
using FormulaChatApi.Services.VectorRepository;
using FormulaChatApi.Services.VectorService;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddEnvironmentVariables();
builder.Services.Configure<RagDbSettings>(
    builder.Configuration.GetSection("RagDbSettings"));

// Add services to the container.
builder.Services.AddSingleton<IAIService, AIService>();
builder.Services.AddSingleton<IVectorRepository, VectorRepository>();
builder.Services.AddSingleton<IVectorService, VectorService>();
builder.Services.AddSingleton<IGeminiClient>(provider =>
    new GeminiClient(provider.GetRequiredService<IHttpClientFactory>(), provider.GetRequiredService<ILogger<GeminiClient>>()));
builder.Services.AddSingleton<IQuestionRepository, QuestionRepository>();
builder.Services.AddSingleton<IQuestionService, QuestionService>();


builder.Services.AddHttpClient("EmbeddingClient", httpClient =>
{
    httpClient.BaseAddress =
        new Uri("https://generativelanguage.googleapis.com/v1beta/models/");

    httpClient.DefaultRequestHeaders.Add("x-goog-api-key", builder.Configuration["Gemini:ApiKey"]);
});

builder.Services.AddHostedService<VectorDbInitialiserService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// app.MapControllers();

app.MapPost("/query", async ([FromBody] Query query, [FromServices] IAIService aiService, [FromServices] IQuestionService questionService ) =>
{
    app.Logger.LogInformation($"Query received: {query.Question}");
    
    var answer = await aiService.GenerateAnswerAsync(query.Question);
    await questionService.InsertQuestionAsync(query.Question, answer);
    
    return Results.Created($"/questions/{query.Question}", query);
});

app.Run();
