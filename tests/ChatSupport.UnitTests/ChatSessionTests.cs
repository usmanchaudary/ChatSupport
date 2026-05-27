using ChatSupport.Domain;
using FluentAssertions;
using Xunit;

namespace ChatSupport.UnitTests;

public class ChatSessionTests
{
    private static readonly DateTimeOffset T0 = new(2026, 5, 26, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Create_starts_queued()
    {
        var session = ChatSession.Create(T0);

        session.Status.Should().Be(SessionStatus.Queued);
        session.LastPolledAt.Should().Be(T0);
        session.CreatedAt.Should().Be(T0);
    }

    [Fact]
    public void Refused_factory_creates_terminal_session()
    {
        var session = ChatSession.Refused(T0);

        session.Status.Should().Be(SessionStatus.Refused);
        session.AssignedAgentId.Should().BeNull();
    }

    [Fact]
    public void Assign_records_the_agent()
    {
        var session = ChatSession.Create(T0);

        session.Assign("agent-1");

        session.Status.Should().Be(SessionStatus.Assigned);
        session.AssignedAgentId.Should().Be("agent-1");
    }

    [Fact]
    public void Poll_updates_LastPolledAt()
    {
        var session = ChatSession.Create(T0);

        session.Poll(T0.AddSeconds(1));

        session.LastPolledAt.Should().Be(T0.AddSeconds(1));
    }

    [Fact]
    public void MarkInactive_keeps_the_assigned_agent_id()
    {
        var session = ChatSession.Create(T0);
        session.Assign("agent-1");

        session.MarkInactive();

        session.Status.Should().Be(SessionStatus.Inactive);
        session.AssignedAgentId.Should().Be("agent-1");
    }
}
