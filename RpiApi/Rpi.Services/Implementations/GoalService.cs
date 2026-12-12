using Rpi.Data.Repositories;
using Rpi.Entities.Models;
using Rpi.Services.Abstractions;
using Rpi.Services.Contracts;
using Rpi.Services.Exceptions;

namespace Rpi.Services.Implementations;

public class GoalService(
    ICurrentUser currentUser,
    IEmployeeAccessPolicy accessPolicy,
    IGoalRepository goals,
    IGoalUpdateRepository goalUpdates,
    IGoalStatusRepository goalStatuses,
    IFiscalYearRepository fiscalYears) : IGoalService
{
    public async Task<IReadOnlyList<GoalResponse>> GetGoalsAsync(
        int? employeeUserId, int? fiscalYearId, CancellationToken cancellationToken = default)
    {
        var targetUserId = employeeUserId ?? currentUser.UserId;
        await accessPolicy.EnsureCanAccessAsync(targetUserId, cancellationToken);

        var result = await goals.GetByEmployeeAsync(targetUserId, fiscalYearId, cancellationToken);
        var latestUpdates = await goalUpdates.GetLatestByGoalIdsAsync(
            result.Select(g => g.GoalId).ToList(), cancellationToken);

        return result
            .Select(g => GoalResponse.From(g, latestUpdates.GetValueOrDefault(g.GoalId)))
            .ToList();
    }

    public async Task<GoalResponse> GetGoalAsync(long goalId, CancellationToken cancellationToken = default)
    {
        var goal = await GetAccessibleGoalAsync(goalId, cancellationToken);
        return await ToResponseAsync(goal, cancellationToken);
    }

    public async Task<GoalResponse> CreateGoalAsync(CreateGoalRequest request, CancellationToken cancellationToken = default)
    {
        var targetUserId = request.EmployeeUserId ?? currentUser.UserId;
        await accessPolicy.EnsureCanManageAsync(targetUserId, cancellationToken);

        EnsureValidDates(request.StartDate, request.TargetDate);

        var fiscalYear = await fiscalYears.GetByIdAsync(request.FiscalYearId, cancellationToken)
            ?? throw new BusinessValidationException($"Fiscal year {request.FiscalYearId} does not exist.");

        if (!fiscalYear.IsActive)
            throw new BusinessValidationException($"Fiscal year '{fiscalYear.Name}' is not active.");

        var goal = new Goal
        {
            FiscalYearId = request.FiscalYearId,
            EmployeeUserId = targetUserId,
            CreatedByUserId = currentUser.UserId,
            Title = request.Title.Trim(),
            Description = request.Description,
            ExpectedResult = request.ExpectedResult,
            StartDate = request.StartDate,
            TargetDate = request.TargetDate,
            Weight = request.Weight,
            DisplayOrder = request.DisplayOrder,
            IsActive = true
        };

        await goals.AddAsync(goal, cancellationToken);
        return GoalResponse.From(goal);
    }

    public async Task<GoalResponse> UpdateGoalAsync(long goalId, UpdateGoalRequest request, CancellationToken cancellationToken = default)
    {
        var goal = await GetManageableGoalAsync(goalId, cancellationToken);

        EnsureValidDates(request.StartDate, request.TargetDate);

        goal.Title = request.Title.Trim();
        goal.Description = request.Description;
        goal.ExpectedResult = request.ExpectedResult;
        goal.StartDate = request.StartDate;
        goal.TargetDate = request.TargetDate;
        goal.Weight = request.Weight;
        goal.DisplayOrder = request.DisplayOrder;
        goal.UpdatedAt = DateTime.UtcNow;

        await goals.UpdateAsync(goal, cancellationToken);
        return await ToResponseAsync(goal, cancellationToken);
    }

    public async Task<IReadOnlyList<GoalUpdateResponse>> GetUpdatesAsync(long goalId, CancellationToken cancellationToken = default)
    {
        await GetAccessibleGoalAsync(goalId, cancellationToken);

        var updates = await goalUpdates.GetByGoalAsync(goalId, cancellationToken);
        return updates.Select(GoalUpdateResponse.From).ToList();
    }

    public async Task<GoalResponse> AddUpdateAsync(long goalId, AddGoalUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var goal = await GetManageableGoalAsync(goalId, cancellationToken);
        var status = await GetStatusAsync(request.GoalStatusId, cancellationToken);

        await goalUpdates.AddAsync(new GoalUpdate
        {
            GoalId = goal.GoalId,
            UpdatedByUserId = currentUser.UserId,
            GoalStatusId = status.GoalStatusId,
            PercentComplete = request.PercentComplete,
            Progress = Clean(request.Progress),
            Issues = Clean(request.Issues),
            NextSteps = Clean(request.NextSteps)
        }, cancellationToken);

        return await ToResponseAsync(goal, cancellationToken);
    }

    public async Task<GoalResponse> SetStatusAsync(long goalId, SetGoalStatusRequest request, CancellationToken cancellationToken = default)
    {
        var goal = await GetManageableGoalAsync(goalId, cancellationToken);
        var status = await GetStatusAsync(request.GoalStatusId, cancellationToken);
        var latest = await goalUpdates.GetLatestAsync(goal.GoalId, cancellationToken);

        // Picking the status the goal already has changes nothing, so no new history row is written.
        if (latest is not null && latest.GoalStatusId == status.GoalStatusId)
            return GoalResponse.From(goal, latest);

        await goalUpdates.AddAsync(new GoalUpdate
        {
            GoalId = goal.GoalId,
            UpdatedByUserId = currentUser.UserId,
            GoalStatusId = status.GoalStatusId,
            PercentComplete = latest?.PercentComplete,
            Progress = latest?.Progress,
            Issues = latest?.Issues,
            NextSteps = latest?.NextSteps
        }, cancellationToken);

        return await ToResponseAsync(goal, cancellationToken);
    }

    public async Task DeleteGoalAsync(long goalId, CancellationToken cancellationToken = default)
    {
        var goal = await GetManageableGoalAsync(goalId, cancellationToken);

        goal.IsActive = false;
        goal.UpdatedAt = DateTime.UtcNow;

        await goals.UpdateAsync(goal, cancellationToken);
    }

    private async Task<Goal> GetManageableGoalAsync(long goalId, CancellationToken cancellationToken)
    {
        var goal = await goals.GetByIdAsync(goalId, cancellationToken)
            ?? throw new NotFoundException($"Goal {goalId} was not found.");
        await accessPolicy.EnsureCanManageAsync(goal.EmployeeUserId, cancellationToken);
        return goal;
    }

    private async Task<Goal> GetAccessibleGoalAsync(long goalId, CancellationToken cancellationToken)
    {
        var goal = await goals.GetByIdAsync(goalId, cancellationToken)
            ?? throw new NotFoundException($"Goal {goalId} was not found.");

        await accessPolicy.EnsureCanAccessAsync(goal.EmployeeUserId, cancellationToken);
        return goal;
    }

    private async Task<GoalStatus> GetStatusAsync(byte goalStatusId, CancellationToken cancellationToken) =>
        await goalStatuses.GetByIdAsync(goalStatusId, cancellationToken)
            ?? throw new BusinessValidationException($"Status {goalStatusId} does not exist.");

    private async Task<GoalResponse> ToResponseAsync(Goal goal, CancellationToken cancellationToken)
    {
        var latest = await goalUpdates.GetLatestAsync(goal.GoalId, cancellationToken);
        return GoalResponse.From(goal, latest);
    }

    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static void EnsureValidDates(DateOnly? startDate, DateOnly? targetDate)
    {
        if (startDate > targetDate)
            throw new BusinessValidationException("StartDate cannot be after TargetDate.");
    }
}
