namespace ChatSupport.Application.Coordination;

// Coordinator and monitor both touch agent/session state from background
// threads, so they share this lock.
public sealed class AgentMutationGate
{
    public object Lock { get; } = new();
}
