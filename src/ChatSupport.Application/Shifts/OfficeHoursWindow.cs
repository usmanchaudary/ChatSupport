namespace ChatSupport.Application.Shifts;

public sealed record OfficeHoursWindow(
    DayOfWeek StartDay,
    DayOfWeek EndDay,
    TimeOnly Start,
    TimeOnly End)
{
    public static OfficeHoursWindow Default { get; } = new(
        StartDay: DayOfWeek.Monday,
        EndDay:   DayOfWeek.Friday,
        Start:    new TimeOnly(9, 0),
        End:      new TimeOnly(18, 0));
}
