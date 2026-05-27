using ChatSupport.Domain;

namespace ChatSupport.Application.Queue;

public interface ISessionQueue
{
    int Count { get; }

    // overflow is on when the queue is at base max during office hours
    bool IsOverflowActive(DateTimeOffset now);

    EnqueueResult TryEnqueue();
    bool TryDequeue(out ChatSession session);

    // Remove sessions that went terminal while still queued.
    int PurgeTerminal();
}
