namespace RpiTracker.Api.Models;

public class MetricTier
{
    public int Id { get; set; }
    public int GoalId { get; set; }
    public Goal? Goal { get; set; }
    public MetricTierLevel Level { get; set; }
    public string Criteria { get; set; } = string.Empty;
}
