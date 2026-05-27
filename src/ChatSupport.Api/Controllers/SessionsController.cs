using System.Diagnostics;
using ChatSupport.Api.Contracts;
using ChatSupport.Application.Queue;
using ChatSupport.Application.Sessions;
using Microsoft.AspNetCore.Mvc;

namespace ChatSupport.Api.Controllers;

[ApiController]
[Route("sessions")]
[Produces("application/json")]
public sealed class SessionsController : ControllerBase
{
    private readonly ISessionQueue _queue;
    private readonly PollSessionHandler _pollHandler;

    public SessionsController(ISessionQueue queue, PollSessionHandler pollHandler)
    {
        _queue = queue;
        _pollHandler = pollHandler;
    }

    [HttpPost]
    [ProducesResponseType(typeof(CreateSessionAcceptedResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(CreateSessionRefusedResponse), StatusCodes.Status503ServiceUnavailable)]
    public ActionResult Create()
    {
        var result = _queue.TryEnqueue();

        switch (result)
        {
            case EnqueueResult.Accepted accepted:
                var body = new CreateSessionAcceptedResponse(
                    accepted.Session.Id,
                    accepted.Session.Status.ToString(),
                    accepted.Session.CreatedAt);
                return Created($"/sessions/{accepted.Session.Id}", body);

            case EnqueueResult.Refused refused:
                Response.Headers.RetryAfter = "1";
                var refusedBody = new CreateSessionRefusedResponse(
                    refused.Session.Id,
                    refused.Session.Status.ToString(),
                    refused.Reason.ToString(),
                    refused.Session.CreatedAt);
                return StatusCode(StatusCodes.Status503ServiceUnavailable, refusedBody);

            default:
                throw new UnreachableException();
        }
    }

    [HttpPost("{id:guid}/poll")]
    [ProducesResponseType(typeof(PollSessionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(TerminalSessionResponse), StatusCodes.Status410Gone)]
    public ActionResult Poll(Guid id)
    {
        var result = _pollHandler.Handle(id);

        return result switch
        {
            PollResult.Ok ok => Ok(new PollSessionResponse(
                ok.Session.Id,
                ok.Session.Status.ToString(),
                ok.Session.AssignedAgentId,
                ok.Session.LastPolledAt)),

            PollResult.NotFound => NotFound(),

            PollResult.Gone gone => StatusCode(
                StatusCodes.Status410Gone,
                new TerminalSessionResponse(id, gone.TerminalStatus.ToString())),

            _ => throw new UnreachableException()
        };
    }
}
