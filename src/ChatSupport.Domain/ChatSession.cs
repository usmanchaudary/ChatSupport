namespace ChatSupport.Domain;

public sealed class ChatSession
{
    public Guid Id { get; }
    public SessionStatus Status { get; private set; }
    public string? AssignedAgentId { get; private set; }
    public DateTimeOffset CreatedAt { get; }
    public DateTimeOffset LastPolledAt { get; private set; }

    private ChatSession(Guid id, SessionStatus status, DateTimeOffset now)
    {
        Id = id;
        Status = status;
        CreatedAt = now;
        LastPolledAt = now;
    }

    public static ChatSession Create(DateTimeOffset now)
        => new(Guid.NewGuid(), SessionStatus.Queued, now);

    public static ChatSession Refused(DateTimeOffset now)
        => new(Guid.NewGuid(), SessionStatus.Refused, now);

    public void Assign(string agentId)
    {
        if (string.IsNullOrWhiteSpace(agentId))
            throw new ArgumentException("Agent id must be provided.", nameof(agentId));

        if (Status != SessionStatus.Queued)
            throw new InvalidOperationException(
                $"Cannot assign session {Id}: status is {Status}, expected Queued.");

        Status = SessionStatus.Assigned;
        AssignedAgentId = agentId;
        Console.WriteLine("+++++++++++++++++++++++++++++++ Assigning session {0} to agent {1}.+++++++++++++++++++++++++++++++", Id, agentId);
    }

    public void Poll(DateTimeOffset now)
    {
        if (Status is SessionStatus.Inactive or SessionStatus.Refused)
            throw new InvalidOperationException(
                $"Cannot poll session {Id}: status is {Status}.");

        LastPolledAt = now;
        Console.WriteLine("+++++++++++++++++++++++++++++++ Polling session {0} at {1}.+++++++++++++++++++++++++++++++", Id, now);
    }

    public void MarkInactive()
    {
        if (Status is SessionStatus.Inactive or SessionStatus.Refused)
            throw new InvalidOperationException(
                $"Cannot mark session {Id} inactive: already {Status}.");

        Status = SessionStatus.Inactive;
        Console.WriteLine("+++++++++++++++++++++++++++++++ Marking session {0} inactive.+++++++++++++++++++++++++++++++", Id);
    }
}
