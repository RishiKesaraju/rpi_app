namespace RpiTracker.Api.Models;

public enum GoalStatus
{
    OnTrack,        // Green
    NeedsAttention, // Yellow
    BehindSchedule  // Red
}

public enum GoalPriority
{
    Low,
    Medium,
    High,
    Critical
}

public enum MetricTierLevel
{
    Insufficient = 1,
    Progressing = 2,
    Successful = 3,
    Distinction = 4
}

public enum UpdateEntryType
{
    Result,
    Progress,
    Issue,
    Action
}
