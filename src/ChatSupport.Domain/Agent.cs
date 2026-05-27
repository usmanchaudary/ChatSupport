namespace ChatSupport.Domain;

public class Agent : IEquatable<Agent>
{
    public string Id { get; }
    public Seniority Seniority { get; }
    public int CurrentChatCount { get; private set; }
    public bool IsDraining { get; private set; }

    public Agent(string id, Seniority seniority)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Agent id must be provided.", nameof(id));

        Id = id;
        Seniority = seniority;
    }

    public void AssignChat()
    {
        if (IsDraining)
            throw new InvalidOperationException($"Agent {Id} is draining and cannot accept new chats.");

        CurrentChatCount++;
    }

    public void ReleaseChat()
    {
        if (CurrentChatCount == 0)
            throw new InvalidOperationException($"Agent {Id} has no chats to release.");

        CurrentChatCount--;
    }

    public void StartDraining() => IsDraining = true;
    public void StopDraining() => IsDraining = false;

    public bool Equals(Agent? other)
        => other is not null && string.Equals(Id, other.Id, StringComparison.Ordinal);

    public override bool Equals(object? obj) => Equals(obj as Agent);
    public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Id);
    public override string ToString() => $"{Id} ({Seniority})";
}
