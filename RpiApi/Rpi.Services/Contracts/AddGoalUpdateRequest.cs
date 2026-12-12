using System.ComponentModel.DataAnnotations;

namespace Rpi.Services.Contracts;

/// <summary>A progress update on a goal: its status, percent complete, and the notes for the next one-on-one.</summary>
public sealed record AddGoalUpdateRequest
{
    [Range(1, 255)]
    public byte GoalStatusId { get; init; }

    [Range(0, 100)]
    public decimal? PercentComplete { get; init; }

    public string? Progress { get; init; }

    public string? Issues { get; init; }

    public string? NextSteps { get; init; }
}
