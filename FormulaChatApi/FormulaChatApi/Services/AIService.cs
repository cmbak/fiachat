using System.Net.Http.Headers;
using System.Text.Json;
using FormulaChatApi.Models;
using FormulaChatApi.Services.Interfaces;

namespace FormulaChatApi.Services;

public class AIService : IAIService
{
    public async Task<Dictionary<string, float[]>> GetEmbeddings(List<string> texts, DateTimeOffset publishTime)
    {
        Dictionary<string, float[]> documentData = [];

        try
        {
            using HttpClient client = new HttpClient();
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

            HttpResponseMessage response = await client.PostAsync(ApiEndpoint, content);

            if (!response.IsSuccessStatusCode)
            {
                throw new ApplicationException($"Error calling Voyage API: {response.ReasonPhrase}");
            }

            string responseBody = await response.Content.ReadAsStringAsync();
            var embeddingResponse = JsonSerializer.Deserialize<EmbeddingResponse>(responseBody);

            if (embeddingResponse?.Data != null)
            {
                foreach (var embeddingResult in embeddingResponse.Data)
                {
                    if (embeddingResult.Index < texts.Length)
                    {
                        documentData[texts[embeddingResult.Index]] =
                            embeddingResult.Embedding.Select(embedding => (float)embedding).ToArray();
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
