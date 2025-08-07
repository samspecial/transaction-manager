using System.Threading.Tasks;
namespace FirstAlly.TransactionManager.WorkerService;

public class SampleWorker : IHostedLifecycleService
{
    private readonly ILogger<SampleWorker> _logger;

    public SampleWorker(ILogger<SampleWorker> logger)
    {
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Worker starts at: {Time}", DateTimeOffset.Now);
        return Task.CompletedTask;
    }
    public Task StartingAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Worker starting at: {Time}", DateTimeOffset.Now);

        return Task.CompletedTask;

    }
    public async Task StartedAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Worker started at: {Time}", DateTimeOffset.Now);

        while (!cancellationToken.IsCancellationRequested)
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("Worker running at: {Time}", DateTimeOffset.Now);
            }
            await Task.Delay(1000, cancellationToken);
        }

        //return Task.CompletedTask;

    }


    public Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Worker stops at: {Time}", DateTimeOffset.Now);

        return Task.CompletedTask;

    }
    public Task StoppingAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Worker stopping at: {Time}", DateTimeOffset.Now);

        return Task.CompletedTask;

    }

    public Task StoppedAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Worker stopped at: {Time}", DateTimeOffset.Now);

        return Task.CompletedTask;

    }
}
