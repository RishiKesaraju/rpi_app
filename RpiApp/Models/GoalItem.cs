namespace RpiApp.Models;

public sealed record GoalItem(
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
	DateTime CreatedAt)
{
	private const int SoonThresholdDays = 14;

	private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

	public bool HasDescription => !string.IsNullOrWhiteSpace(Description);

	public bool HasExpectedResult => !string.IsNullOrWhiteSpace(ExpectedResult);

	public bool HasWeight => Weight.HasValue;

	public string WeightLabel => Weight.HasValue ? $"{Weight.Value:0.##}%" : string.Empty;

	public bool HasDates => StartDate.HasValue || TargetDate.HasValue;

	public string DateRangeLabel => (StartDate, TargetDate) switch
	{
		({ } start, { } target) => $"{start:MMM d} → {target:MMM d, yyyy}",
		({ } start, null) => $"Starts {start:MMM d, yyyy}",
		(null, { } target) => $"Until {target:MMM d, yyyy}",
		_ => string.Empty
	};

	public DueTone DueTone
	{
		get
		{
			if (TargetDate is not { } target)
				return DueTone.None;

			var days = target.DayNumber - Today.DayNumber;
			return days < 0 ? DueTone.Overdue : days <= SoonThresholdDays ? DueTone.Soon : DueTone.OnTrack;
		}
	}

	public string DueLabel
	{
		get
		{
			if (TargetDate is not { } target)
				return "No due date";

			var days = target.DayNumber - Today.DayNumber;
			return days switch
			{
				< -1 => $"Overdue by {-days} days",
				-1 => "Overdue by 1 day",
				0 => "Due today",
				1 => "Due tomorrow",
				<= SoonThresholdDays => $"Due in {days} days",
				_ => $"Due {target:MMM d}"
			};
		}
	}
}
