using Microsoft.EntityFrameworkCore;
using RpiTracker.Api.Data;
using RpiTracker.Api.Models;

namespace RpiTracker.Api.Services;

public interface IGoalService
{
    Task<List<Goal>> GetGoalsForEmployeeAsync(int employeeId);
    Task<Goal?> GetGoalByIdAsync(int goalId);
    Task<Goal> CreateGoalAsync(Goal goal);
    Task UpdateGoalAsync(Goal goal);
    Task UpdateGoalStatusAsync(int goalId, GoalStatus status);
    Task DeleteGoalAsync(int goalId);
    Task<UpdateEntry> AddUpdateEntryAsync(UpdateEntry entry);
    Task<Dictionary<GoalStatus, int>> GetStatusSummaryAsync(int employeeId);
}

public class GoalService : IGoalService
{
    private readonly RpiDbContext _db;

    public GoalService(RpiDbContext db)
    {
        _db = db;
    }

    public async Task<List<Goal>> GetGoalsForEmployeeAsync(int employeeId) =>
        await _db.Goals.Where(g => !g.IsArchived && g.EmployeeId == employeeId).OrderBy(g => g.GoalNumber).ToListAsync();

    public async Task<Goal?> GetGoalByIdAsync(int goalId) =>
        await _db.Goals
            .Include(g => g.MetricTiers)
            .Include(g => g.UpdateEntries).ThenInclude(e => e.CreatedBy)
            .Include(g => g.Employee)
            .FirstOrDefaultAsync(g => g.Id == goalId);

    public async Task<Goal> CreateGoalAsync(Goal goal)
    {
        _db.Goals.Add(goal);
        await _db.SaveChangesAsync();
        return goal;
    }

    public async Task UpdateGoalAsync(Goal goal)
    {
        var existing = await _db.Goals.Include(g => g.MetricTiers).FirstOrDefaultAsync(g => g.Id == goal.Id);
        if (existing is null) return;

        existing.GoalNumber = goal.GoalNumber;
        existing.Description = goal.Description;
        existing.FiscalYear = goal.FiscalYear;
        existing.Priority = goal.Priority;
        existing.TargetDate = goal.TargetDate;

        foreach (var tier in existing.MetricTiers)
        {
            var updated = goal.MetricTiers.FirstOrDefault(t => t.Level == tier.Level);
            if (updated is not null) tier.Criteria = updated.Criteria;
        }

        await _db.SaveChangesAsync();
    }

    public async Task UpdateGoalStatusAsync(int goalId, GoalStatus status)
    {
        var goal = await _db.Goals.FindAsync(goalId);
        if (goal is null) return;
        goal.Status = status;
        await _db.SaveChangesAsync();
    }

    public async Task DeleteGoalAsync(int goalId)
    {
        var goal = await _db.Goals.FindAsync(goalId);
        if (goal is null) return;
        _db.Goals.Remove(goal);
        await _db.SaveChangesAsync();
    }

    public async Task<UpdateEntry> AddUpdateEntryAsync(UpdateEntry entry)
    {
        _db.UpdateEntries.Add(entry);
        await _db.SaveChangesAsync();
        return await _db.UpdateEntries.Include(e => e.CreatedBy).FirstAsync(e => e.Id == entry.Id);
    }

    public async Task<Dictionary<GoalStatus, int>> GetStatusSummaryAsync(int employeeId)
    {
        var goals = await GetGoalsForEmployeeAsync(employeeId);
        return goals.GroupBy(g => g.Status).ToDictionary(g => g.Key, g => g.Count());
    }
}
