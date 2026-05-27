using ChatSupport.Domain;
using FluentAssertions;
using Xunit;

namespace ChatSupport.UnitTests;

public class CapacityCalculatorTests
{
    private readonly CapacityCalculator _calc = new();

    [Theory]
    [InlineData(Seniority.Junior,   4)]
    [InlineData(Seniority.MidLevel, 6)]
    [InlineData(Seniority.Senior,   8)]
    [InlineData(Seniority.TeamLead, 5)]
    public void PerAgent_capacity_matches_spec(Seniority seniority, int expected)
    {
        _calc.PerAgent(seniority).Should().Be(expected);
    }

    [Fact]
    public void Two_mids_and_a_junior_have_capacity_16_and_queue_24()
    {
        // (2 x 10 x 0.6) + (1 x 10 x 0.4) = 16, queue = 24
        var team = TeamWith(Seniority.MidLevel, Seniority.MidLevel, Seniority.Junior);

        _calc.TeamCapacity(team).Should().Be(16);
        _calc.MaxQueueSize(team).Should().Be(24);
    }

    [Fact]
    public void Queue_size_rounds_down_for_fractional_capacity()
    {
        // TL alone: cap 5, 5 * 1.5 = 7.5 -> 7
        var team = TeamWith(Seniority.TeamLead);

        _calc.MaxQueueSize(team).Should().Be(7);
    }

    private static Team TeamWith(params Seniority[] seniorities)
    {
        var agents = seniorities
            .Select((s, i) => new Agent($"a{i}", s))
            .ToList();
        return new Team("T", agents);
    }
}
