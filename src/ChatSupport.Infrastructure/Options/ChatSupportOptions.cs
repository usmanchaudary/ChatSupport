using System.ComponentModel.DataAnnotations;

namespace ChatSupport.Infrastructure.Options;

public sealed class ChatSupportOptions
{
    public const string SectionName = "ChatSupport";

    [Required]
    public OfficeHoursOptions OfficeHours { get; set; } = new();

    [Required, MinLength(1)]
    public List<ShiftOptions> Shifts { get; set; } = new();

    [Required]
    public CoordinatorOptions Coordinator { get; set; } = new();

    [Required]
    public MonitorOptions Monitor { get; set; } = new();
}

public sealed class OfficeHoursOptions
{
    [Required] public DayOfWeek StartDay { get; set; } = DayOfWeek.Monday;
    [Required] public DayOfWeek EndDay { get; set; } = DayOfWeek.Friday;
    [Required] public TimeOnly Start { get; set; } = new(9, 0);
    [Required] public TimeOnly End { get; set; } = new(18, 0);
}

public sealed class ShiftOptions
{
    [Required, MinLength(1)] public string Name { get; set; } = "";
    [Required, MinLength(1)] public string TeamName { get; set; } = "";
    [Required] public TimeOnly Start { get; set; }
    [Required] public TimeOnly End { get; set; }
}

public sealed class CoordinatorOptions
{
    [Required]
    public TimeSpan TickInterval { get; set; } = TimeSpan.FromMilliseconds(500);
}

public sealed class MonitorOptions
{
    [Required]
    public TimeSpan TickInterval { get; set; } = TimeSpan.FromSeconds(1);

    [Required]
    public TimeSpan InactivityThreshold { get; set; } = TimeSpan.FromSeconds(3);
}
