using RpiApp.Models;

namespace RpiApp.Services;

public interface IGoalEditor
{
	/// <summary>Opens the goal form (new goal when <paramref name="goal"/> is null). Returns true if something was saved.</summary>
	Task<bool> EditAsync(GoalItem? goal);
}
