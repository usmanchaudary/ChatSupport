using ChatSupport.Application.Coordination;
using ChatSupport.Application.Sessions;
using ChatSupport.Application.Shifts;
using ChatSupport.Domain;
using ChatSupport.UnitTests.Fixtures;
using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace ChatSupport.UnitTests;

public class SessionMonitorTests
{
    private readonly FakeTimeProvider _time;
    private readonly ShiftSchedule _schedule;
    private readonly InMemorySessionRegistry _registry;
    private readonly SessionMonitor _monitor;

    public SessionMonitorTests()
    {
        _time = new FakeTimeProvider(startDateTime: TestTimes.Tuesday(10, 0));
        _schedule = TestShifts.Default();
        _registry = new InMemorySessionRegistry();
        _monitor = new SessionMonitor(_time, _registry, _schedule, new AgentMutationGate());
    }

    [Fact]
    public void Session_past_threshold_is_marked_inactive()
    {
        var session = AddQueued();

        _time.Advance(TimeSpan.FromMilliseconds(3500));
        _monitor.Tick();

        session.Status.Should().Be(SessionStatus.Inactive);
    }

    [Fact]
    public void Recently_polled_session_is_left_alone()
    {
        var session = AddQueued();

        _time.Advance(TimeSpan.FromSeconds(2));
        _monitor.Tick();

        session.Status.Should().Be(SessionStatus.Queued);
    }

    [Fact]
    public void Inactive_session_frees_its_agent()
    {
        var teamA = _schedule.GetActiveTeam(_time.GetUtcNow());
        var jnr = teamA.Agents.Single(a => a.Seniority == Seniority.Junior);

        var session = AddQueued();
        session.Assign(jnr.Id);
        jnr.AssignChat();

        _time.Advance(TimeSpan.FromMilliseconds(3500));
        _monitor.Tick();

        session.Status.Should().Be(SessionStatus.Inactive);
        jnr.CurrentChatCount.Should().Be(0);
    }

    [Fact]
    public void Exactly_3_seconds_is_not_yet_inactive()
    {
        // Strict > check - "3 missed polls" lets the 3.0s mark slide.
        var session = AddQueued();

        _time.Advance(TimeSpan.FromSeconds(3));
        _monitor.Tick();

        session.Status.Should().Be(SessionStatus.Queued);
    }

    private ChatSession AddQueued()
    {
        var session = ChatSession.Create(_time.GetUtcNow());
        _registry.Add(session);
        return session;
    }
}
