using ChatSupport.Domain;
using FluentAssertions;
using Xunit;

namespace ChatSupport.UnitTests;

public class AssignmentStrategyTests
{
    private readonly AssignmentStrategy _strategy = new(new CapacityCalculator());

    [Fact]
    public void Junior_fills_up_before_senior_takes_any()
    {
        var snr = new Agent("snr", Seniority.Senior);
        var jnr = new Agent("jnr", Seniority.Junior);
        var agents = new[] { snr, jnr };

        AssignSequentially(agents, count: 5);

        jnr.CurrentChatCount.Should().Be(4);
        snr.CurrentChatCount.Should().Be(1);
    }

    [Fact]
    public void Mid_stays_free_while_juniors_have_room()
    {
        var jnr1 = new Agent("jnr-a", Seniority.Junior);
        var jnr2 = new Agent("jnr-b", Seniority.Junior);
        var mid  = new Agent("mid",   Seniority.MidLevel);

        AssignSequentially(new[] { jnr1, jnr2, mid }, count: 6);

        jnr1.CurrentChatCount.Should().Be(3);
        jnr2.CurrentChatCount.Should().Be(3);
        mid.CurrentChatCount.Should().Be(0);
    }

    [Fact]
    public void Spills_to_next_tier_when_lower_tier_is_full()
    {
        var jnr = new Agent("jnr", Seniority.Junior);
        for (int i = 0; i < 4; i++) jnr.AssignChat();
        var mid = new Agent("mid", Seniority.MidLevel);

        _strategy.PickAgent(new[] { jnr, mid }).Should().Be(mid);
    }

    [Fact]
    public void Skips_draining_agents()
    {
        var draining = new Agent("jnr-a", Seniority.Junior);
        draining.StartDraining();
        var active = new Agent("jnr-b", Seniority.Junior);

        _strategy.PickAgent(new[] { draining, active }).Should().Be(active);
    }

    [Fact]
    public void Returns_null_when_everyone_is_at_capacity()
    {
        var jnr = new Agent("jnr", Seniority.Junior);
        for (int i = 0; i < 4; i++) jnr.AssignChat();

        _strategy.PickAgent(new[] { jnr }).Should().BeNull();
    }

    private void AssignSequentially(IReadOnlyList<Agent> agents, int count)
    {
        for (int i = 0; i < count; i++)
        {
            var picked = _strategy.PickAgent(agents);
            picked.Should().NotBeNull();
            picked!.AssignChat();
        }
    }
}
