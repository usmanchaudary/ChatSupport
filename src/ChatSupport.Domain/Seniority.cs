namespace ChatSupport.Domain;

public enum Seniority
{
    Junior,
    MidLevel,
    Senior,
    TeamLead
}

public static class SeniorityExtensions
{
    public static double Multiplier(this Seniority seniority) => seniority switch
    {
        Seniority.Junior   => 0.4,
        Seniority.MidLevel => 0.6,
        Seniority.Senior   => 0.8,
        Seniority.TeamLead => 0.5,
        _ => throw new ArgumentOutOfRangeException(nameof(seniority), seniority, null)
    };
}
