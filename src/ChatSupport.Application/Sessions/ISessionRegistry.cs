using ChatSupport.Domain;

namespace ChatSupport.Application.Sessions;

public interface ISessionRegistry
{
    int Count { get; }
    IEnumerable<ChatSession> Active { get; }
    IEnumerable<ChatSession> All { get; } // for the /status endpoint

    void Add(ChatSession session);
    bool TryGet(Guid id, out ChatSession session);
}
