namespace RpiTracker.Api.Models;

public class Goal
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }
    public AppUser? Employee { get; set; }

    public string GoalNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int FiscalYear { get; set; }
    public GoalStatus Status { get; set; } = GoalStatus.OnTrack;
    public GoalPriority Priority { get; set; } = GoalPriority.Medium;
    public DateTime? TargetDate { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public bool IsArchived { get; set; }

    public List<MetricTier> MetricTiers { get; set; } = new();
    public List<UpdateEntry> UpdateEntries { get; set; } = new();
}
