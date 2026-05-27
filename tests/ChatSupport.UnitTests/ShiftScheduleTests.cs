using ChatSupport.Application.Shifts;
using ChatSupport.UnitTests.Fixtures;
using FluentAssertions;
using Xunit;

namespace ChatSupport.UnitTests;

public class ShiftScheduleTests
{
    private readonly ShiftSchedule _schedule = TestShifts.Default();

    [Theory]
    [InlineData(10, "A")]
    [InlineData(15, "B")]
    [InlineData(23, "C")]
    [InlineData(2,  "C")] // wraps past midnight
    [InlineData(5,  "C")]
    public void GetActiveTeam_returns_the_team_on_shift(int hour, string expectedTeam)
    {
        var team = _schedule.GetActiveTeam(TestTimes.Tuesday(hour, 0));

        team.Name.Should().Be(expectedTeam);
    }

    [Theory]
    [InlineData(9,  true)]
    [InlineData(13, true)]
    [InlineData(18, false)] // closing minute is exclusive
    [InlineData(8,  false)]
    public void IsOfficeHours_respects_the_configured_window(int hour, bool expected)
    {
        _schedule.IsOfficeHours(TestTimes.Tuesday(hour, 0)).Should().Be(expected);
    }

    [Fact]
    public void Weekend_is_outside_office_hours()
    {
        _schedule.IsOfficeHours(TestTimes.Saturday(14, 0)).Should().BeFalse();
    }
}
