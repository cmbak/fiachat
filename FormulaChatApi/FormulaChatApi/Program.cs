using FormulaChatApi.Clients;
using FormulaChatApi.Configuration;
using FormulaChatApi.Models;
using FormulaChatApi.Services.AI;
using FormulaChatApi.Services.ChunkRepository;
using FormulaChatApi.Services.ChunkService;
using FormulaChatApi.Services.QuestionRepository;
using FormulaChatApi.Services.QuestionService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddEnvironmentVariables();

builder.Services.Configure<RagDbSettings>(
    builder.Configuration.GetSection("RagDbSettings"));

builder.Services.Configure<GeminiConfiguration>(builder.Configuration.GetSection("Gemini"));

// Add services to the container.
builder.Services.AddSingleton<IAiService, AiService>();
builder.Services.AddSingleton<IChunkRepository, ChunkRepository>();
builder.Services.AddSingleton<IChunkService, ChunkService>();

builder.Services.AddSingleton<IEmbeddingClient>(provider =>
    new EmbeddingClient(
        provider.GetRequiredService<IHttpClientFactory>(),
        provider.GetRequiredService<ILogger<EmbeddingClient>>(),
        provider.GetRequiredService<IOptions<GeminiConfiguration>>()));

builder.Services.AddSingleton<IQuestionRepository, QuestionRepository>();
builder.Services.AddSingleton<IQuestionService, QuestionService>();


builder.Services.AddHttpClient("EmbeddingClient", httpClient =>
{
    httpClient.BaseAddress =
        new Uri("https://generativelanguage.googleapis.com/v1beta/models/");

    httpClient.DefaultRequestHeaders.Add("x-goog-api-key", builder.Configuration["Gemini:ApiKey"]);
});

// builder.Services.AddHostedService<VectorDbInitialiserService>();

builder.Services.AddProblemDetails();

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

app.MapPost("/query", async ([FromBody] Query query, [FromServices] IAiService aiService, [FromServices] IQuestionService questionService ) =>
{
    app.Logger.LogInformation("Query received: {QueryQuestion}", query.Question);
    
    var answer = await aiService.GenerateAnswerAsync(query.Question);
    await questionService.InsertQuestionAsync(query.Question, answer);
    
    return Results.Created($"/questions/{query.Question}", answer);
});

app.Run();
