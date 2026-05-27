using ChatSupport.Domain;

namespace ChatSupport.Infrastructure.Configuration;

public static class ProductionTeams
{
    public const string TeamAName = "A";
    public const string TeamBName = "B";
    public const string TeamCName = "C";
    public const string OverflowName = "Overflow";

    public static Team A() => new(TeamAName,
    [
        new Agent("a-tl",   Seniority.TeamLead),
        new Agent("a-mid1", Seniority.MidLevel),
        new Agent("a-mid2", Seniority.MidLevel),
        new Agent("a-jnr",  Seniority.Junior)
    ]);

    public static Team B() => new(TeamBName,
    [
        new Agent("b-snr",  Seniority.Senior),
        new Agent("b-mid",  Seniority.MidLevel),
        new Agent("b-jnr1", Seniority.Junior),
        new Agent("b-jnr2", Seniority.Junior)
    ]);

    public static Team C() => new(TeamCName,
    [
        new Agent("c-mid1", Seniority.MidLevel),
        new Agent("c-mid2", Seniority.MidLevel)
    ]);

    public static Team Overflow() => new(OverflowName,
    [
        new Agent("ov1", Seniority.Junior),
        new Agent("ov2", Seniority.Junior),
        new Agent("ov3", Seniority.Junior),
        new Agent("ov4", Seniority.Junior),
        new Agent("ov5", Seniority.Junior),
        new Agent("ov6", Seniority.Junior)
    ]);

    public static IReadOnlyDictionary<string, Team> ByName() =>
        new Dictionary<string, Team>(StringComparer.Ordinal)
        {
            [TeamAName] = A(),
            [TeamBName] = B(),
            [TeamCName] = C()
        };
}
