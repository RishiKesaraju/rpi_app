using Rpi.Entities.Models;

namespace Rpi.Services.Contracts;

/// <summary>The latest progress update recorded on a goal (null on the goal when none exists yet).</summary>
public sealed record GoalCurrentStatusResponse(
    byte GoalStatusId,
    string Code,
    string Name,
    decimal? PercentComplete,
    string? Progress,
    string? Issues,
    string? NextSteps,
    DateTime UpdatedAt)
{
    public static GoalCurrentStatusResponse From(GoalUpdate update) => new(
        update.GoalStatusId,
        update.GoalStatus.Code,
        update.GoalStatus.Name,
        update.PercentComplete,
        update.Progress,
        update.Issues,
        update.NextSteps,
        update.CreatedAt);
}

public sealed record GoalResponse(
    long GoalId,
    int FiscalYearId,
    int EmployeeUserId,
    int CreatedByUserId,
    string Title,
    string? Description,
    string? ExpectedResult,
    DateOnly? StartDate,
    DateOnly? TargetDate,
    decimal? Weight,
    int DisplayOrder,
    DateTime CreatedAt,
    GoalCurrentStatusResponse? CurrentStatus = null)
{
    public static GoalResponse From(Goal goal, GoalUpdate? latestUpdate = null) => new(
        goal.GoalId,
        goal.FiscalYearId,
        goal.EmployeeUserId,
        goal.CreatedByUserId,
        goal.Title,
        goal.Description,
        goal.ExpectedResult,
        goal.StartDate,
        goal.TargetDate,
        goal.Weight,
        goal.DisplayOrder,
        goal.CreatedAt,
        latestUpdate is null ? null : GoalCurrentStatusResponse.From(latestUpdate));
}
