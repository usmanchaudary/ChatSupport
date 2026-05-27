using ChatSupport.Domain;

namespace ChatSupport.Application.Queue;

public abstract record EnqueueResult
{
    private EnqueueResult() { }

    public sealed record Accepted(ChatSession Session) : EnqueueResult;
    public sealed record Refused(ChatSession Session, RefusalReason Reason) : EnqueueResult;
}
