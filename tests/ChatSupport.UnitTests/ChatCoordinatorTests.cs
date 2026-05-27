using ChatSupport.Application.Coordination;
using ChatSupport.Application.Queue;
using ChatSupport.Application.Sessions;
using ChatSupport.Application.Shifts;
using ChatSupport.Domain;
using ChatSupport.UnitTests.Fixtures;
using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace ChatSupport.UnitTests;

public class ChatCoordinatorTests
{
    private readonly FakeTimeProvider _time;
    private readonly ShiftSchedule _schedule;
    private readonly InMemorySessionRegistry _registry;
    private readonly SessionQueue _queue;
    private readonly ChatCoordinator _coordinator;

    public ChatCoordinatorTests()
    {
        _time = new FakeTimeProvider(startDateTime: TestTimes.Tuesday(10, 0));
        _schedule = TestShifts.Default();
        _registry = new InMemorySessionRegistry();
        var capacity = new CapacityCalculator();
        _queue = new SessionQueue(_time, _schedule, capacity, _registry);
        var strategy = new AssignmentStrategy(capacity);
        _coordinator = new ChatCoordinator(_time, _schedule, _queue, strategy, new AgentMutationGate());
    }

    [Fact]
    public void Tick_assigns_to_the_junior_first()
    {
        _queue.TryEnqueue();
        var teamA = _schedule.GetActiveTeam(_time.GetUtcNow());

        _coordinator.Tick();

        var jnr = teamA.Agents.Single(a => a.Seniority == Seniority.Junior);
        jnr.CurrentChatCount.Should().Be(1);
        _queue.Count.Should().Be(0);
    }

    [Fact]
    public void Tick_stops_at_team_capacity()
    {
        // Team A capacity = 21. Queue 22 sessions (still within base max).
        for (int i = 0; i < 22; i++) _queue.TryEnqueue();

        _coordinator.Tick();

        var teamA = _schedule.GetActiveTeam(_time.GetUtcNow());
        teamA.Agents.Sum(a => a.CurrentChatCount).Should().Be(21);
        _queue.Count.Should().Be(1);
    }

    [Fact]
    public void Draining_agents_finish_existing_chats_but_get_no_new_ones()
    {
        _queue.TryEnqueue();
        _coordinator.Tick(); // 10:00 - Team A junior takes it

        var teamA = _schedule.GetActiveTeam(TestTimes.Tuesday(10, 0));
        var jnrA = teamA.Agents.Single(a => a.Seniority == Seniority.Junior);
        jnrA.CurrentChatCount.Should().Be(1);

        _time.SetUtcNow(TestTimes.Tuesday(15, 0));
        for (int i = 0; i < 4; i++) _queue.TryEnqueue();
        _coordinator.Tick();

        jnrA.CurrentChatCount.Should().Be(1); // kept existing
        jnrA.IsDraining.Should().BeTrue();

        var teamB = _schedule.GetActiveTeam(TestTimes.Tuesday(15, 0));
        teamB.Agents.Where(a => a.Seniority == Seniority.Junior)
                    .Sum(a => a.CurrentChatCount).Should().Be(4);
    }

    [Fact]
    public void Overflow_picks_up_the_backlog()
    {
        // Saturate Team A's capacity (21), then queue enough to push to base max (31).
        for (int i = 0; i < 21; i++) _queue.TryEnqueue();
        _coordinator.Tick();
        for (int i = 0; i < 31; i++) _queue.TryEnqueue();
        _queue.IsOverflowActive(_time.GetUtcNow()).Should().BeTrue();

        _coordinator.Tick();

        // Team A is full, so the whole overflow team (6 juniors x cap 4 = 24)
        // should be put to work in this single tick - not just one agent.
        _schedule.OverflowTeam.Agents.Sum(a => a.CurrentChatCount).Should().Be(24);
        _queue.Count.Should().Be(31 - 24); // only the sessions over total capacity remain
    }

    [Fact]
    public void Stale_queued_session_is_skipped()
    {
        var session = ((EnqueueResult.Accepted)_queue.TryEnqueue()).Session;
        // User abandoned the chat; the monitor marked it inactive while it was
        // still sitting in the FIFO queue (it is not removed at that point).
        session.MarkInactive();

        var act = () => _coordinator.Tick();

        act.Should().NotThrow();
        _queue.Count.Should().Be(0);
        var teamA = _schedule.GetActiveTeam(_time.GetUtcNow());
        teamA.Agents.Sum(a => a.CurrentChatCount).Should().Be(0);
    }
}
