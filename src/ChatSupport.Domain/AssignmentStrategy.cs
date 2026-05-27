namespace ChatSupport.Domain;

// Juniors first, seniors kept free to assist. Lowest load wins within a tier.
public sealed class AssignmentStrategy
{
    private readonly CapacityCalculator _capacity;

    private static readonly Seniority[] TierOrder =
    {
        Seniority.Junior,
        Seniority.MidLevel,
        Seniority.TeamLead,
        Seniority.Senior
    };

    public AssignmentStrategy(CapacityCalculator capacity)
    {
        _capacity = capacity ?? throw new ArgumentNullException(nameof(capacity));
    }

    public Agent? PickAgent(IEnumerable<Agent> agents)
    {
        if (agents is null)
            throw new ArgumentNullException(nameof(agents));

        var pool = agents as IReadOnlyCollection<Agent> ?? agents.ToList();

        foreach (var tier in TierOrder)
        {
            var candidate = pool
                .Where(a => a.Seniority == tier)
                .Where(a => !a.IsDraining)
                .Where(a => a.CurrentChatCount < _capacity.PerAgent(a.Seniority))
                .OrderBy(a => a.CurrentChatCount)
                .ThenBy(a => a.Id, StringComparer.Ordinal)
                .FirstOrDefault();

            if (candidate is not null)
                return candidate;
        }

        return null;
    }
}
