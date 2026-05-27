using System.Collections.Concurrent;
using ChatSupport.Domain;

namespace ChatSupport.Application.Sessions;

public sealed class InMemorySessionRegistry : ISessionRegistry
{
    private readonly ConcurrentDictionary<Guid, ChatSession> _sessions = new();

    public int Count => _sessions.Count;

    public IEnumerable<ChatSession> Active =>
        _sessions.Values.Where(s =>
            s.Status is SessionStatus.Queued or SessionStatus.Assigned);

    public IEnumerable<ChatSession> All => _sessions.Values;

    public void Add(ChatSession session)
    {
        ArgumentNullException.ThrowIfNull(session);

        if (!_sessions.TryAdd(session.Id, session))
            throw new InvalidOperationException(
                $"Session {session.Id} is already registered.");
    }

    public bool TryGet(Guid id, out ChatSession session)
        => _sessions.TryGetValue(id, out session!);
}
