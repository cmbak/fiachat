using FormulaChatApi.Services.ChunkService;

namespace FormulaChatApi.Services;

public class VectorDbInitialiserService(IChunkService chunkService) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await chunkService.CreateVectorIndexAsync();
        Console.WriteLine();
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}