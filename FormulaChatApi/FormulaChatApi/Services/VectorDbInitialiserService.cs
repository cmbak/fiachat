using FormulaChatApi.Services.Interfaces;
using FormulaChatApi.Services.VectorService;

namespace FormulaChatApi.Services;

public class VectorDbInitialiserService : IHostedService
{
    private readonly IVectorService _vectorService;

    public VectorDbInitialiserService(IVectorService vectorService)
    {
        _vectorService = vectorService;
    }
    
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await _vectorService.CreateVectorIndexAsync();
        Console.WriteLine();
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}