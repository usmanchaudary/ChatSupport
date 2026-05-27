using ChatSupport.Application.Sessions;
using ChatSupport.Application.Shifts;
using ChatSupport.Domain;

namespace ChatSupport.Application.Coordination;

public class SessionMonitor
{
    public static readonly TimeSpan DefaultInactivityThreshold = TimeSpan.FromSeconds(3);

    private readonly TimeProvider _time;
    private readonly ISessionRegistry _registry;
    private readonly IShiftSchedule _schedule;
    private readonly AgentMutationGate _gate;
    private readonly TimeSpan _threshold;

    public SessionMonitor(
        TimeProvider time,
        ISessionRegistry registry,
        IShiftSchedule schedule,
        AgentMutationGate gate,
        TimeSpan? inactivityThreshold = null)
    {
        _time = time;
        _registry = registry;
        _schedule = schedule;
        _gate = gate;
        _threshold = inactivityThreshold ?? DefaultInactivityThreshold;
    }

    public void Tick()
    {
        var now = _time.GetUtcNow();
        var snapshot = _registry.Active.ToList();

        lock (_gate.Lock)
        {
            foreach (var session in snapshot)
            {
                if (session.Status is not (SessionStatus.Queued or SessionStatus.Assigned))
                    continue;

                if (now - session.LastPolledAt <= _threshold)
                    continue;

                var assignedAgentId = session.AssignedAgentId;
                session.MarkInactive();

                if (assignedAgentId is not null)
                {
                    var agent = FindAgent(assignedAgentId);
                    agent?.ReleaseChat();
                }
            }
        }
    }

    private Agent? FindAgent(string agentId)
        => _schedule.AllAgents.FirstOrDefault(a => a.Id == agentId);
}
