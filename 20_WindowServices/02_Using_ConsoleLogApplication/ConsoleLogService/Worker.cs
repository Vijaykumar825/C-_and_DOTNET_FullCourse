namespace ConsoleLogService;

public class Worker(ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Console Log Service started at: {time}", DateTimeOffset.Now);

        while (!stoppingToken.IsCancellationRequested)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation("Console Log Service performing heart-beat check at: {time}", DateTimeOffset.Now);
            }

            // Simulate some background processing
            await DoWorkAsync(stoppingToken);

            await Task.Delay(5000, stoppingToken);
        }

        logger.LogInformation("Console Log Service is stopping at: {time}", DateTimeOffset.Now);
    }

    private async Task DoWorkAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Background task executing...");
        // Add actual work logic here if needed
        await Task.CompletedTask;
    }

}
