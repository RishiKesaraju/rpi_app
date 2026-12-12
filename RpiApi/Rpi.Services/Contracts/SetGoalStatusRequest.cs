using System.ComponentModel.DataAnnotations;

namespace Rpi.Services.Contracts;

/// <summary>Quick status change. The percent and notes of the previous update are carried forward.</summary>
public sealed record SetGoalStatusRequest
{
    [Range(1, 255)]
    public byte GoalStatusId { get; init; }
}
