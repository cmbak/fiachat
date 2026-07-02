using FormulaChatApi.Configuration;
using Google.GenAI;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Retry;

namespace FormulaChatApi.Clients;

public class AnswerClient(ILogger<AnswerClient> logger, IOptions<GeminiConfiguration> geminiConfiguration)
    : IAnswerClient
{
    public async Task<string?> GenerateAnswerAsync(string question, string context, bool docFound)
    {
        try
        {
            await using var client = new Client(apiKey: geminiConfiguration.Value.ApiKey);

            var prompt = $"""
                          You are an unbiased provider of historical F1 stewarding decisions.
                          Answer the following question, giving the most weighting to the given context in your response.
                          If no relevant FIA documents have been found, prefix the answer with a short disclaimer.
                          If no relevant FIA documents have been found, then search the web and other sources for an answer.
                          You must provide some form of answer, excluding any disclaimer.
                          Context: {context}
                          Question: {question}
                          Relevant FIA Decision documents found in database: {docFound}
                          """;

            var response = await Pipeline.ExecuteAsync(async _ => await client.Models.GenerateContentAsync(
                model: "gemini-3.5-flash", contents: prompt
            ));

            return response.Candidates?[0].Content?.Parts?[0].Text
                ?? throw new InvalidOperationException("No response from AI client");
        }
        catch (Exception e)
        {
            logger.LogError(e.ToString());
            throw;
        }
    }

    private static readonly ResiliencePipeline Pipeline = new ResiliencePipelineBuilder()
        .AddRetry(new RetryStrategyOptions
        {
            ShouldHandle = new PredicateBuilder().Handle<ServerError>(),
            BackoffType = DelayBackoffType.Exponential,
            UseJitter = true,
            MaxRetryAttempts = 3,
            Delay = TimeSpan.FromSeconds(5),
        })
        .Build();
}
