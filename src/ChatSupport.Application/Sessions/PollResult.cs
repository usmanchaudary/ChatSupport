using ChatSupport.Domain;

namespace ChatSupport.Application.Sessions;

public abstract record PollResult
{
    public sealed record Ok(ChatSession Session) : PollResult;
    public sealed record NotFound : PollResult;
    public sealed record Gone(SessionStatus TerminalStatus) : PollResult;
}
