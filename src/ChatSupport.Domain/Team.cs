namespace ChatSupport.Domain;

public record Team(string Name, IReadOnlyList<Agent> Agents);
