using FormulaChatApi.Services.VectorService;

namespace FormulaChatApi.Services;

public class VectorDbInitialiserService(IVectorService vectorService) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await vectorService.CreateVectorIndexAsync();
        Console.WriteLine();
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}