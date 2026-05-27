using System.Net;
using System.Net.Http.Json;
using ChatSupport.Api.Contracts;
using FluentAssertions;
using Xunit;

namespace ChatSupport.IntegrationTests;

public class SessionEndpointTests : IClassFixture<ChatSupportApiFactory>
{
    private readonly ChatSupportApiFactory _factory;
    private readonly HttpClient _client;

    public SessionEndpointTests(ChatSupportApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task POST_sessions_returns_201()
    {
        // depends on wall-clock time landing in a shift with free capacity,
        // which is always true here. Would use FakeTimeProvider for anything
        // time-sensitive.
        var response = await _client.PostAsync("/sessions", content: null);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var body = await response.Content.ReadFromJsonAsync<CreateSessionAcceptedResponse>();
        body.Should().NotBeNull();
        body!.Id.Should().NotBe(Guid.Empty);
        body.Status.Should().Be("Queued");
        body.CreatedAt.Should().BeWithin(TimeSpan.FromSeconds(5)).Before(DateTimeOffset.UtcNow);
    }

    [Fact]
    public async Task POST_sessions_sets_Location_header()
    {
        var response = await _client.PostAsync("/sessions", content: null);

        response.Headers.Location.Should().NotBeNull();
        response.Headers.Location!.ToString().Should().StartWith("/sessions/");
    }

    [Fact]
    public async Task Poll_updates_LastPolledAt()
    {
        var create = await _client.PostAsync("/sessions", content: null);
        var session = (await create.Content.ReadFromJsonAsync<CreateSessionAcceptedResponse>())!;
        var pollUrl = $"/sessions/{session.Id}/poll";

        // Wait a tiny moment so LastPolledAt visibly differs from CreatedAt.
        await Task.Delay(50);
        var poll = await _client.PostAsync(pollUrl, content: null);

        poll.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await poll.Content.ReadFromJsonAsync<PollSessionResponse>();
        body.Should().NotBeNull();
        body!.Id.Should().Be(session.Id);
        body.Status.Should().BeOneOf("Queued", "Assigned");
        body.LastPolledAt.Should().BeAfter(session.CreatedAt);
    }

    [Fact]
    public async Task POST_poll_returns_404_for_unknown_session_id()
    {
        var unknown = Guid.NewGuid();
        var response = await _client.PostAsync($"/sessions/{unknown}/poll", content: null);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task POST_poll_returns_410_when_session_is_inactive()
    {
        // Create a session, mark it inactive via the registry directly, then poll.
        // Cleaner than waiting for the monitor's inactivity sweep.
        var create = await _client.PostAsync("/sessions", content: null);
        var session = (await create.Content.ReadFromJsonAsync<CreateSessionAcceptedResponse>())!;

        //var registry = _factory.GetService<ChatSupport.Application.Sessions.ISessionRegistry>();
        //registry.TryGet(session.Id, out var entity).Should().BeTrue();
        //entity.MarkInactive();
        //delay for the monitor to mark it inactive
        await Task.Delay(ChatSupport.Application.Coordination.SessionMonitor.DefaultInactivityThreshold + TimeSpan.FromSeconds(1));

        var poll = await _client.PostAsync($"/sessions/{session.Id}/poll", content: null);

        poll.StatusCode.Should().Be(HttpStatusCode.Gone);
        var body = await poll.Content.ReadFromJsonAsync<TerminalSessionResponse>();
        body.Should().NotBeNull();
        body!.TerminalStatus.Should().Be("Inactive");
    }

    [Fact]
    public async Task After_coordinator_tick_a_queued_session_becomes_Assigned()
    {
        var create = await _client.PostAsync("/sessions", content: null);
        var session = (await create.Content.ReadFromJsonAsync<CreateSessionAcceptedResponse>())!;
        session.Status.Should().Be("Queued");

        _factory.TickCoordinator();

        var poll = await _client.PostAsync($"/sessions/{session.Id}/poll", content: null);
        var body = await poll.Content.ReadFromJsonAsync<PollSessionResponse>();
        body!.Status.Should().Be("Assigned");
        body.AssignedAgentId.Should().NotBeNullOrEmpty();
    }
}
