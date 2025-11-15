using System.Net.Http.Headers;
using System.Text.Json;
using FormulaChatApi.Models;
using FormulaChatApi.Services.Interfaces;

namespace FormulaChatApi.Services;

public class AIService : IAIService
{
    public async Task<Dictionary<string, float[]>> GetEmbeddingsAsync(List<string> texts, DateTimeOffset publishTime)
    {
        Dictionary<string, float[]> documentData = [];

        try
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", VoyageApiKey);
            
            var requestBody = new
            {
                input = texts,
                model = EmbeddingModelName,
                truncation = true
            };

            var content = new StringContent(
                JsonSerializer.Serialize(requestBody),
                System.Text.Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync(ApiEndpoint, content);

            if (!response.IsSuccessStatusCode)
            {
                throw new ApplicationException($"Error calling Voyage API: {response.ReasonPhrase}");
            }

            var responseBody = await response.Content.ReadAsStringAsync();
            var embeddingResponse = JsonSerializer.Deserialize<EmbeddingResponse>(responseBody);

            if (embeddingResponse?.Data != null)
            {
                foreach (var embeddingResult in embeddingResponse.Data)
                {
                    if (embeddingResult.Index < texts.Count)
                    {
                        documentData[texts[embeddingResult.Index]] =
                            embeddingResult.Embedding.Select(embedding => (float) embedding).ToArray();
                    }
                }
            }

            return documentData;
        }
        catch (Exception e)
        {
            // TODO change exception type?
            throw new ApplicationException(e.Message);
        }
    }
}
