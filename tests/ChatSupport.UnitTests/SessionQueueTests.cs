using ChatSupport.Application.Queue;
using ChatSupport.Application.Sessions;
using ChatSupport.Application.Shifts;
using ChatSupport.Domain;
using ChatSupport.UnitTests.Fixtures;
using FluentAssertions;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace ChatSupport.UnitTests;

public class SessionQueueTests
{
    // Team A base max = 31. Team A + Overflow effective max = 67.
    private const int TeamAMaxQueue        = 31;
    private const int TeamAPlusOverflowMax = 67;

    private readonly FakeTimeProvider _time;
    private readonly ShiftSchedule _schedule;
    private readonly InMemorySessionRegistry _registry;
    private readonly SessionQueue _queue;

    public SessionQueueTests()
    {
        _time = new FakeTimeProvider(startDateTime: TestTimes.Tuesday(10, 0));
        _schedule = TestShifts.Default();
        _registry = new InMemorySessionRegistry();
        _queue = new SessionQueue(_time, _schedule, new CapacityCalculator(), _registry);
    }

    [Fact]
    public void TryDequeue_returns_sessions_in_FIFO_order()
    {
        var s1 = ((EnqueueResult.Accepted)_queue.TryEnqueue()).Session;
        var s2 = ((EnqueueResult.Accepted)_queue.TryEnqueue()).Session;
        var s3 = ((EnqueueResult.Accepted)_queue.TryEnqueue()).Session;

        _queue.TryDequeue(out var first);
        _queue.TryDequeue(out var second);
        _queue.TryDequeue(out var third);

        first.Id.Should().Be(s1.Id);
        second.Id.Should().Be(s2.Id);
        third.Id.Should().Be(s3.Id);
    }

    [Fact]
    public void Refuses_at_night_when_queue_is_full()
    {
        // Tuesday 23:00 - Team C on shift, outside office hours.
        // Team C base max = 18 (2 mid x 6 = 12 capacity x 1.5).
        _time.SetUtcNow(TestTimes.Tuesday(23, 0));
        for (int i = 0; i < 18; i++) _queue.TryEnqueue();

        var refused = _queue.TryEnqueue();

        ((EnqueueResult.Refused)refused).Reason
            .Should().Be(RefusalReason.OutsideOfficeHours);
        _queue.Count.Should().Be(18);
    }

    [Fact]
    public void Refuses_when_overflow_is_also_full()
    {
        for (int i = 0; i < TeamAPlusOverflowMax; i++) _queue.TryEnqueue();

        var refused = _queue.TryEnqueue();

        ((EnqueueResult.Refused)refused).Reason
            .Should().Be(RefusalReason.OverflowFull);
    }

    [Fact]
    public void Overflow_engages_at_base_max()
    {
        for (int i = 0; i < TeamAMaxQueue - 1; i++) _queue.TryEnqueue();
        _queue.IsOverflowActive(_time.GetUtcNow()).Should().BeFalse();

        _queue.TryEnqueue(); // hits base max

        _queue.IsOverflowActive(_time.GetUtcNow()).Should().BeTrue();
    }

    [Fact]
    public void Refused_session_is_not_added_to_the_registry()
    {
        _time.SetUtcNow(TestTimes.Tuesday(23, 0));
        for (int i = 0; i < 18; i++) _queue.TryEnqueue();

        _queue.TryEnqueue(); // refused

        _registry.Count.Should().Be(18);
    }

    [Fact]
    public void PurgeTerminal_removes_abandoned_sessions()
    {
        // Fill the base queue, then every session is abandoned (marked inactive)
        // while still queued. Without a purge they would keep counting toward
        // capacity and wrongly refuse new, live requests.
        var sessions = new List<ChatSession>();
        for (int i = 0; i < TeamAMaxQueue; i++)
            sessions.Add(((EnqueueResult.Accepted)_queue.TryEnqueue()).Session);

        foreach (var s in sessions) s.MarkInactive();

        var removed = _queue.PurgeTerminal();

        removed.Should().Be(TeamAMaxQueue);
        _queue.Count.Should().Be(0);
        _queue.TryEnqueue().Should().BeOfType<EnqueueResult.Accepted>();
    }
}
