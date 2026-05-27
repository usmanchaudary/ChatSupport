using ChatSupport.Application.Coordination;
using ChatSupport.Infrastructure.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ChatSupport.Infrastructure.Hosting;

public sealed class SessionMonitorHostedService : BackgroundService
{
    private readonly SessionMonitor _monitor;
    private readonly TimeProvider _time;
    private readonly TimeSpan _interval;
    private readonly ILogger<SessionMonitorHostedService> _logger;

    public SessionMonitorHostedService(
        SessionMonitor monitor,
        TimeProvider time,
        IOptions<ChatSupportOptions> options,
        ILogger<SessionMonitorHostedService> logger)
    {
        _monitor = monitor;
        _time = time;
        _interval = options.Value.Monitor.TickInterval;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Session monitor running, checking every {Interval}", _interval);

        using var timer = new PeriodicTimer(_interval, _time);

        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken).ConfigureAwait(false))
            {
                try { _monitor.Tick(); }
                catch (Exception ex) { _logger.LogError(ex, "Monitor tick failed"); }
            }
        }
        catch (OperationCanceledException) { }

        _logger.LogInformation("Session monitor stopped");
    }
}
