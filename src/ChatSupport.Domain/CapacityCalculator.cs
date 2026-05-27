namespace ChatSupport.Domain;

public sealed class CapacityCalculator
{
    private const int MaxConcurrency = 10;
    private const double QueueMultiplier = 1.5;

    // "rounded down" per the spec. Round to a few places before flooring so a
    // float artefact like 5.9999999999 can't truncate 10 * 0.6 down to 5.
    public int PerAgent(Seniority seniority)
        => (int)Math.Floor(Math.Round(MaxConcurrency * seniority.Multiplier(), 6));

    public int TeamCapacity(Team team)
        => team.Agents.Sum(a => PerAgent(a.Seniority));

    public int MaxQueueSize(Team team)
        => (int)Math.Floor(Math.Round(TeamCapacity(team) * QueueMultiplier, 6));
}
