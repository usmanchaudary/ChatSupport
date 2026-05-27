using ChatSupport.Application.Coordination;
using ChatSupport.Domain;

namespace ChatSupport.Application.Sessions;

public sealed class PollSessionHandler
{
    private readonly TimeProvider _time;
    private readonly ISessionRegistry _registry;
    private readonly AgentMutationGate _gate;

    public PollSessionHandler(
        TimeProvider time,
        ISessionRegistry registry,
        AgentMutationGate gate)
    {
        _time = time;
        _registry = registry;
        _gate = gate;
    }

    public PollResult Handle(Guid sessionId)
    {
        if (!_registry.TryGet(sessionId, out var session))
            return new PollResult.NotFound();

        // lock so the monitor can't kill the session between the status check
        // and the poll update
        lock (_gate.Lock)
        {
            if (session.Status is SessionStatus.Inactive or SessionStatus.Refused)
                return new PollResult.Gone(session.Status);

            session.Poll(_time.GetUtcNow());
            return new PollResult.Ok(session);
        }
    }
}
