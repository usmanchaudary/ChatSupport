using ChatSupport.Application.Sessions;
using ChatSupport.Domain;
using FluentAssertions;
using Xunit;

namespace ChatSupport.UnitTests;

public class InMemorySessionRegistryTests
{
    private static readonly DateTimeOffset T0 = new(2026, 5, 26, 10, 0, 0, TimeSpan.Zero);
    private readonly InMemorySessionRegistry _registry = new();

    [Fact]
    public void Add_then_TryGet_round_trips()
    {
        var session = ChatSession.Create(T0);
        _registry.Add(session);

        _registry.TryGet(session.Id, out var found).Should().BeTrue();
        found.Should().BeSameAs(session);
    }

    [Fact]
    public void Active_excludes_terminal_sessions()
    {
        var queued = ChatSession.Create(T0);
        var inactive = ChatSession.Create(T0);
        inactive.MarkInactive();
        var refused = ChatSession.Refused(T0);
        _registry.Add(queued);
        _registry.Add(inactive);
        _registry.Add(refused);

        _registry.Active.Should().ContainSingle().Which.Should().BeSameAs(queued);
    }
}
