using ChatSupport.Domain;
using FluentAssertions;
using Xunit;

namespace ChatSupport.UnitTests;

public class AgentTests
{
    [Fact]
    public void AssignChat_increments_count()
    {
        var agent = new Agent("a1", Seniority.MidLevel);

        agent.AssignChat();
        agent.AssignChat();

        agent.CurrentChatCount.Should().Be(2);
    }

    [Fact]
    public void ReleaseChat_decrements_count()
    {
        var agent = new Agent("a1", Seniority.Junior);
        agent.AssignChat();

        agent.ReleaseChat();

        agent.CurrentChatCount.Should().Be(0);
    }

    [Fact]
    public void AssignChat_throws_when_draining()
    {
        var agent = new Agent("a1", Seniority.Junior);
        agent.StartDraining();

        Assert.Throws<InvalidOperationException>(() => agent.AssignChat());
    }

    [Fact]
    public void Draining_agent_can_still_release_existing_chats()
    {
        var agent = new Agent("a1", Seniority.Junior);
        agent.AssignChat();
        agent.AssignChat();
        agent.StartDraining();

        agent.ReleaseChat();

        agent.CurrentChatCount.Should().Be(1);
    }
}
