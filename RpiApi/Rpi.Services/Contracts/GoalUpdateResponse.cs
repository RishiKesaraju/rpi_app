using Rpi.Entities.Models;

namespace Rpi.Services.Contracts;

/// <summary>One entry in a goal's update history.</summary>
public sealed record GoalUpdateResponse(
    long GoalUpdateId,
    long GoalId,
    byte GoalStatusId,
    string StatusCode,
    string StatusName,
    decimal? PercentComplete,
    string? Progress,
    string? Issues,
    string? NextSteps,
    int UpdatedByUserId,
    string UpdatedByName,
    DateTime CreatedAt)
{
    public static GoalUpdateResponse From(GoalUpdate update) => new(
        update.GoalUpdateId,
        update.GoalId,
        update.GoalStatusId,
        update.GoalStatus.Code,
        update.GoalStatus.Name,
        update.PercentComplete,
        update.Progress,
        update.Issues,
        update.NextSteps,
        update.UpdatedByUserId,
        $"{update.UpdatedByUser.FirstName} {update.UpdatedByUser.LastName}".Trim(),
        update.CreatedAt);
}
