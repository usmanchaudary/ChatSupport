using ChatSupport.Application.Sessions;
using ChatSupport.Application.Shifts;
using ChatSupport.Domain;

namespace ChatSupport.Application.Queue;

public sealed class SessionQueue : ISessionQueue
{
    private readonly Queue<ChatSession> _queue = new();
    private readonly object _lock = new();

    private readonly TimeProvider _time;
    private readonly IShiftSchedule _schedule;
    private readonly CapacityCalculator _capacity;
    private readonly ISessionRegistry _registry;

    public SessionQueue(
        TimeProvider time,
        IShiftSchedule schedule,
        CapacityCalculator capacity,
        ISessionRegistry registry)
    {
        _time = time ?? throw new ArgumentNullException(nameof(time));
        _schedule = schedule ?? throw new ArgumentNullException(nameof(schedule));
        _capacity = capacity;
        _registry = registry;
    }

    public int Count
    {
        get
        {
            lock (_lock) { return _queue.Count; }
        }
    }

    public bool IsOverflowActive(DateTimeOffset now)
    {
        var activeTeam = _schedule.GetActiveTeam(now);
        var baseMax = _capacity.MaxQueueSize(activeTeam);

        lock (_lock)
        {
            return _queue.Count >= baseMax && _schedule.IsOfficeHours(now);
        }
    }

    public EnqueueResult TryEnqueue()
    {
        var now = _time.GetUtcNow();
        var activeTeam = _schedule.GetActiveTeam(now);
        var baseMax = _capacity.MaxQueueSize(activeTeam);

        lock (_lock)
        {
            if (_queue.Count < baseMax)
                return AcceptLocked(now);

            if (!_schedule.IsOfficeHours(now))
                return new EnqueueResult.Refused(
                    ChatSession.Refused(now),
                    RefusalReason.OutsideOfficeHours);

            var effectiveMax = ComputeEffectiveMaxWithOverflow(activeTeam);

            return _queue.Count < effectiveMax
                ? AcceptLocked(now)
                : new EnqueueResult.Refused(
                    ChatSession.Refused(now),
                    RefusalReason.OverflowFull);
        }
    }

    public bool TryDequeue(out ChatSession session)
    {
        lock (_lock)
        {
            return _queue.TryDequeue(out session!);
        }
    }

    public int PurgeTerminal()
    {
        lock (_lock)
        {
            if (_queue.Count == 0)
                return 0;

            var live = _queue.Where(s => s.Status == SessionStatus.Queued).ToArray();
            var removed = _queue.Count - live.Length;
            if (removed == 0)
                return 0;

            _queue.Clear();
            foreach (var s in live)
                _queue.Enqueue(s);

            return removed;
        }
    }

    private EnqueueResult.Accepted AcceptLocked(DateTimeOffset now)
    {
        var session = ChatSession.Create(now);
        _queue.Enqueue(session);
        _registry.Add(session);
        return new EnqueueResult.Accepted(session);
    }

    private int ComputeEffectiveMaxWithOverflow(Team activeTeam)
    {
        var effectiveAgents = activeTeam.Agents
            .Concat(_schedule.OverflowTeam.Agents)
            .ToList();
        var effectiveTeam = new Team(activeTeam.Name, effectiveAgents);
        return _capacity.MaxQueueSize(effectiveTeam);
    }
}
