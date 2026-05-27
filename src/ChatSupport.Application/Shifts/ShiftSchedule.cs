using ChatSupport.Domain;

namespace ChatSupport.Application.Shifts;

public sealed class ShiftSchedule : IShiftSchedule
{
    private readonly IReadOnlyList<Shift> _shifts;
    private readonly OfficeHoursWindow _officeHours;

    public Team OverflowTeam { get; }

    public IEnumerable<Agent> AllAgents =>
        _shifts.SelectMany(s => s.Team.Agents).Concat(OverflowTeam.Agents);

    public ShiftSchedule(
        IEnumerable<Shift> shifts,
        Team overflowTeam,
        OfficeHoursWindow officeHours)
    {
        _shifts = shifts.ToList();
        OverflowTeam = overflowTeam;
        _officeHours = officeHours;

        if (_shifts.Count == 0)
            throw new ArgumentException("Need at least one shift.", nameof(shifts));
    }

    public Team GetActiveTeam(DateTimeOffset now)
    {
        var time = TimeOnly.FromDateTime(now.DateTime);

        foreach (var shift in _shifts)
        {
            if (Contains(shift.Start, shift.End, time))
                return shift.Team;
        }

        throw new InvalidOperationException(
            $"No configured shift covers {now:o} (time {time}). Shifts must cover 24 hours.");
    }

    public bool IsOfficeHours(DateTimeOffset now)
    {
        if (!DayInRange(now.DayOfWeek, _officeHours.StartDay, _officeHours.EndDay))
            return false;

        var time = TimeOnly.FromDateTime(now.DateTime);
        return Contains(_officeHours.Start, _officeHours.End, time);
    }

    // [start, end) - handles midnight wrap (start > end).
    private static bool Contains(TimeOnly start, TimeOnly end, TimeOnly t)
    {
        if (start == end) return false;

        return start < end
            ? t >= start && t < end
            : t >= start || t < end;
    }

    private static bool DayInRange(DayOfWeek day, DayOfWeek start, DayOfWeek end)
    {
        return start <= end
            ? day >= start && day <= end
            : day >= start || day <= end;
    }
}
