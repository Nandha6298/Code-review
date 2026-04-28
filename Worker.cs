using Microsoft.Extensions.Options;

namespace WorkerService;

public sealed class Worker(
    ILogger<Worker> logger,
    IOptions<WorkerOptions> options) : BackgroundService
{
    private readonly ILogger<Worker> _logger = logger;
    private readonly WorkerOptions _options = options.Value;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Worker service started for job '{JobName}' with an interval of {IntervalSeconds} second(s).",
            _options.JobName,
            _options.IntervalSeconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            var startedAt = DateTimeOffset.UtcNow;

            _logger.LogInformation(
                "Running job '{JobName}' at {StartedAt:O}.",
                _options.JobName,
                startedAt);

            // TODO: Replace this placeholder with the concrete requirement implementation.
            await Task.Delay(TimeSpan.FromSeconds(_options.IntervalSeconds), stoppingToken);
        }
    }
}
