using ChatSupport.Domain;

namespace ChatSupport.Application.Shifts;

public interface IShiftSchedule
{
    Team GetActiveTeam(DateTimeOffset now);
    Team OverflowTeam { get; }
    IEnumerable<Agent> AllAgents { get; }
    bool IsOfficeHours(DateTimeOffset now);
}
