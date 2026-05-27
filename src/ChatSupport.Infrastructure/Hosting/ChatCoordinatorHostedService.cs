using ChatSupport.Application.Coordination;
using ChatSupport.Infrastructure.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ChatSupport.Infrastructure.Hosting;

public sealed class ChatCoordinatorHostedService : BackgroundService
{
    private readonly ChatCoordinator _coordinator;
    private readonly TimeProvider _time;
    private readonly TimeSpan _interval;
    private readonly ILogger<ChatCoordinatorHostedService> _logger;

    public ChatCoordinatorHostedService(
        ChatCoordinator coordinator,
        TimeProvider time,
        IOptions<ChatSupportOptions> options,
        ILogger<ChatCoordinatorHostedService> logger)
    {
        _coordinator = coordinator;
        _time = time;
        _interval = options.Value.Coordinator.TickInterval;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Coordinator started (interval: {Interval})", _interval);

        using var timer = new PeriodicTimer(_interval, _time);

        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken).ConfigureAwait(false))
            {
                try { _coordinator.Tick(); }
                catch (Exception ex) { _logger.LogError(ex, "Coordinator tick failed"); }
            }
        }
        catch (OperationCanceledException) { }

        _logger.LogInformation("Coordinator stopped");
    }
}
