//using ChatSupport.Application.Queue;
//using ChatSupport.Application.Sessions;
//using ChatSupport.Application.Shifts;
//using ChatSupport.Domain;
//using Microsoft.AspNetCore.Mvc;

//namespace ChatSupport.Api.Controllers;

//[ApiController]
//[Route("status")]
//[Produces("application/json")]
//public sealed class StatusController : ControllerBase
//{
//    private readonly TimeProvider _time;
//    private readonly IShiftSchedule _schedule;
//    private readonly ISessionQueue _queue;
//    private readonly ISessionRegistry _registry;
//    private readonly CapacityCalculator _capacity;

//    public StatusController(
//        TimeProvider time,
//        IShiftSchedule schedule,
//        ISessionQueue queue,
//        ISessionRegistry registry,
//        CapacityCalculator capacity)
//    {
//        _time = time;
//        _schedule = schedule;
//        _queue = queue;
//        _registry = registry;
//        _capacity = capacity;
//    }

//    [HttpGet]
//    public ActionResult Get()
//    {
//        var now = _time.GetUtcNow();
//        var activeTeam = _schedule.GetActiveTeam(now);

//        var baseMax = _capacity.MaxQueueSize(activeTeam);
//        var effectiveTeam = new Team(activeTeam.Name,
//            activeTeam.Agents.Concat(_schedule.OverflowTeam.Agents).ToList());
//        var effectiveMax = _capacity.MaxQueueSize(effectiveTeam);

//        var agents = _schedule.AllAgents.Select(a => new
//        {
//            a.Id,
//            Seniority = a.Seniority.ToString(),
//            CurrentChats = a.CurrentChatCount,
//            MaxConcurrency = _capacity.PerAgent(a.Seniority),
//            a.IsDraining
//        }).ToList();

//        var byStatus = _registry.All
//            .GroupBy(s => s.Status)
//            .ToDictionary(g => g.Key, g => g.Count());

//        return Ok(new
//        {
//            Now = now,
//            ActiveTeam = activeTeam.Name,
//            IsOfficeHours = _schedule.IsOfficeHours(now),
//            Queue = new
//            {
//                Depth = _queue.Count,
//                BaseMaxQueue = baseMax,
//                EffectiveMaxWithOverflow = effectiveMax,
//                IsOverflowActive = _queue.IsOverflowActive(now)
//            },
//            Agents = agents,
//            Sessions = new
//            {
//                TotalKnown = _registry.Count,
//                Queued = byStatus.GetValueOrDefault(SessionStatus.Queued),
//                Assigned = byStatus.GetValueOrDefault(SessionStatus.Assigned),
//                Inactive = byStatus.GetValueOrDefault(SessionStatus.Inactive),
//                Refused = byStatus.GetValueOrDefault(SessionStatus.Refused)
//            }
//        });
//    }
//}
