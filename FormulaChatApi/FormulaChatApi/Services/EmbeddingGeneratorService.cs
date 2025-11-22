using FormulaChatApi.Services.Interfaces;

namespace FormulaChatApi.Services;

public class EmbeddingGeneratorService : IEmbeddingGeneratorService
{
    private readonly IAIService _aiService;
    private readonly IDocumentService _documentService;

    public EmbeddingGeneratorService(IAIService aiService, IDocumentService documentService)
    {
        _aiService = aiService;
        _documentService = documentService;
    }

    public async Task GenerateEmbeddingsAsync(List<string> textChunks, DateTimeOffset time)
    {
        if (textChunks.Count == 0) 
        {
            throw new ArgumentException("Text chunks must be provided");    
        }
        
        var docs = new Dictionary<string, float[]>();
        try
        {
            var embeddings = await _aiService.GetEmbeddingsAsync(textChunks, time);
            
            // Pair embeddings with the chunked text used to get it
            var index = 0;
            foreach (var embedding in embeddings)
            {
                docs[textChunks[index]] = embedding.Value;
                index++;
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new ApplicationException($"Error creating embeddings for text chunk {e.Message}");
        }

        await _documentService.AddDocumentsAsync(docs, time);
    }
}