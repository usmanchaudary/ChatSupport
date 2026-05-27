using ChatSupport.Domain;
using FluentAssertions;
using Xunit;

namespace ChatSupport.UnitTests;

public class SeniorityTests
{
    [Theory]
    [InlineData(Seniority.Junior, 0.4)]
    [InlineData(Seniority.MidLevel, 0.6)]
    [InlineData(Seniority.Senior, 0.8)]
    [InlineData(Seniority.TeamLead, 0.5)]
    public void Multiplier_returns_spec_value_for_each_seniority(
        Seniority seniority, double expected)
    {
        seniority.Multiplier().Should().Be(expected);
    }

    [Fact]
    public void Multiplier_throws_for_unknown_seniority_value()
    {
        var unknown = (Seniority)999;

        var act = () => unknown.Multiplier();

        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
