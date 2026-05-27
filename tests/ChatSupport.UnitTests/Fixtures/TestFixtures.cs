using ChatSupport.Application.Shifts;
using ChatSupport.Domain;

namespace ChatSupport.UnitTests.Fixtures;

internal static class TestTeams
{
    public static Team A() => new("A",
    [
        new Agent("a-tl",   Seniority.TeamLead),
        new Agent("a-mid1", Seniority.MidLevel),
        new Agent("a-mid2", Seniority.MidLevel),
        new Agent("a-jnr",  Seniority.Junior)
    ]);

    public static Team B() => new("B",
    [
        new Agent("b-snr",  Seniority.Senior),
        new Agent("b-mid",  Seniority.MidLevel),
        new Agent("b-jnr1", Seniority.Junior),
        new Agent("b-jnr2", Seniority.Junior)
    ]);

    public static Team C() => new("C",
    [
        new Agent("c-mid1", Seniority.MidLevel),
        new Agent("c-mid2", Seniority.MidLevel)
    ]);

    public static Team Overflow() => new("Overflow",
    [
        new Agent("ov1", Seniority.Junior),
        new Agent("ov2", Seniority.Junior),
        new Agent("ov3", Seniority.Junior),
        new Agent("ov4", Seniority.Junior),
        new Agent("ov5", Seniority.Junior),
        new Agent("ov6", Seniority.Junior)
    ]);
}

internal static class TestShifts
{
    public static Shift ShiftA(Team a) => new("Morning", new TimeOnly(6, 0),  new TimeOnly(14, 0), a);
    public static Shift ShiftB(Team b) => new("Evening", new TimeOnly(14, 0), new TimeOnly(22, 0), b);
    public static Shift ShiftC(Team c) => new("Night",   new TimeOnly(22, 0), new TimeOnly(6, 0),  c);

    public static ShiftSchedule Default() => new(
        shifts:       [ShiftA(TestTeams.A()), ShiftB(TestTeams.B()), ShiftC(TestTeams.C())],
        overflowTeam: TestTeams.Overflow(),
        officeHours:  OfficeHoursWindow.Default);
}

internal static class TestTimes
{
    // 26 May 2026 is a Tuesday.
    private static readonly DateTimeOffset BaseDay =
        new(2026, 5, 26, 0, 0, 0, TimeSpan.Zero);

    public static DateTimeOffset Tuesday(int hour, int minute = 0)
        => BaseDay.AddHours(hour).AddMinutes(minute);

    // 30 May 2026 is a Saturday.
    public static DateTimeOffset Saturday(int hour, int minute = 0)
        => new(2026, 5, 30, hour, minute, 0, TimeSpan.Zero);
}
