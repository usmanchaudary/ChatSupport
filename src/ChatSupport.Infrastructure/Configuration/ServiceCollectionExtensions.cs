using ChatSupport.Application.Coordination;
using ChatSupport.Application.Queue;
using ChatSupport.Application.Sessions;
using ChatSupport.Application.Shifts;
using ChatSupport.Domain;
using ChatSupport.Infrastructure.Hosting;
using ChatSupport.Infrastructure.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ChatSupport.Infrastructure.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddChatSupport(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<ChatSupportOptions>()
            .Bind(configuration.GetSection(ChatSupportOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<CapacityCalculator>();
        services.AddSingleton<AgentMutationGate>();

        services.AddSingleton<ISessionRegistry, InMemorySessionRegistry>();
        services.AddSingleton<IShiftSchedule>(BuildShiftSchedule);
        services.AddSingleton<ISessionQueue, SessionQueue>();
        services.AddSingleton<AssignmentStrategy>();

        services.AddSingleton<ChatCoordinator>();
        services.AddSingleton<SessionMonitor>(BuildSessionMonitor);
        services.AddSingleton<PollSessionHandler>();

        services.AddHostedService<ChatCoordinatorHostedService>();
        services.AddHostedService<SessionMonitorHostedService>();

        return services;
    }

    private static IShiftSchedule BuildShiftSchedule(IServiceProvider sp)
    {
        var options = sp.GetRequiredService<IOptions<ChatSupportOptions>>().Value;
        var teamsByName = ProductionTeams.ByName();

        var shifts = options.Shifts.Select(s =>
        {
            if (!teamsByName.TryGetValue(s.TeamName, out var team))
                throw new InvalidOperationException(
                    $"Shift '{s.Name}' references unknown team '{s.TeamName}'. " +
                    $"Known: {string.Join(", ", teamsByName.Keys)}.");

            return new Shift(s.Name, s.Start, s.End, team);
        });

        var officeHours = new OfficeHoursWindow(
            StartDay: options.OfficeHours.StartDay,
            EndDay:   options.OfficeHours.EndDay,
            Start:    options.OfficeHours.Start,
            End:      options.OfficeHours.End);

        return new ShiftSchedule(shifts, ProductionTeams.Overflow(), officeHours);
    }

    private static SessionMonitor BuildSessionMonitor(IServiceProvider sp)
    {
        var options = sp.GetRequiredService<IOptions<ChatSupportOptions>>().Value;
        return new SessionMonitor(
            time:                sp.GetRequiredService<TimeProvider>(),
            registry:            sp.GetRequiredService<ISessionRegistry>(),
            schedule:            sp.GetRequiredService<IShiftSchedule>(),
            gate:                sp.GetRequiredService<AgentMutationGate>(),
            inactivityThreshold: options.Monitor.InactivityThreshold);
    }
}
