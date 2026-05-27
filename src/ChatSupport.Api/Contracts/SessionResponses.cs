namespace ChatSupport.Api.Contracts;

public sealed record CreateSessionAcceptedResponse(
    Guid Id,
    string Status,
    DateTimeOffset CreatedAt);

public sealed record CreateSessionRefusedResponse(
    Guid Id,
    string Status,
    string Reason,
    DateTimeOffset CreatedAt);

public sealed record PollSessionResponse(
    Guid Id,
    string Status,
    string? AssignedAgentId,
    DateTimeOffset LastPolledAt);

public sealed record TerminalSessionResponse(
    Guid Id,
    string TerminalStatus);
