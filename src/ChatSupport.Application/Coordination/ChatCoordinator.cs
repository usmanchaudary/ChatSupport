using ChatSupport.Application.Queue;
using ChatSupport.Application.Shifts;
using ChatSupport.Domain;

namespace ChatSupport.Application.Coordination;

public class ChatCoordinator
{
    private readonly TimeProvider _time;
    private readonly IShiftSchedule _schedule;
    private readonly ISessionQueue _queue;
    private readonly AssignmentStrategy _strategy;
    private readonly AgentMutationGate _gate;

    public ChatCoordinator(
        TimeProvider time,
        IShiftSchedule schedule,
        ISessionQueue queue,
        AssignmentStrategy strategy,
        AgentMutationGate gate)
    {
        _time = time ?? throw new ArgumentNullException(nameof(time));
        _schedule = schedule ?? throw new ArgumentNullException(nameof(schedule));
        _queue = queue ?? throw new ArgumentNullException(nameof(queue));
        _strategy = strategy;
        _gate = gate;
    }

    public void Tick()
    {
        var now = _time.GetUtcNow();
        var activeTeam = _schedule.GetActiveTeam(now);

        lock (_gate.Lock)
        {
            _queue.PurgeTerminal(); // clear dead entries before measuring capacity

            // compute once - overflow state is stable for the whole drain
            var overflowActive = _queue.IsOverflowActive(now);

            UpdateDrainingStates(activeTeam, overflowActive);
            DrainQueueToAvailableAgents(activeTeam, overflowActive);
        }
    }

    private void UpdateDrainingStates(Team activeTeam, bool overflowActive)
    {
        var overflowTeam = _schedule.OverflowTeam;

        foreach (var agent in _schedule.AllAgents)
        {
            bool shouldBeWorking =
                activeTeam.Agents.Contains(agent)
                || (overflowActive && overflowTeam.Agents.Contains(agent));

            if (shouldBeWorking)
            {
                if (agent.IsDraining)
                    agent.StopDraining();
            }
            else
            {
                if (!agent.IsDraining) 
                    agent.StartDraining();
            }
        }
    }

    private void DrainQueueToAvailableAgents(Team activeTeam, bool overflowActive)
    {
        var pool = overflowActive
            ? activeTeam.Agents.Concat(_schedule.OverflowTeam.Agents).ToList()
            : (IReadOnlyCollection<Agent>)activeTeam.Agents;

        // Pick agent BEFORE dequeue so we don't disturb FIFO order if nobody
        // can take the next session.
        while (true)
        {
            var agent = _strategy.PickAgent(pool);
            if (agent is null) break;

            if (!_queue.TryDequeue(out var session)) break;

            session.Assign(agent.Id);
            agent.AssignChat();
        }
    }
}
