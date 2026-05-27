using ChatSupport.Domain;

namespace ChatSupport.Application.Shifts;

public sealed record Shift(string Name, TimeOnly Start, TimeOnly End, Team Team);
