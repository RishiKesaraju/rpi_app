namespace RpiApp.Models;

public sealed record CreateGoalInput(
	int FiscalYearId,
	string Title,
	string? Description,
	string? ExpectedResult,
	DateOnly? StartDate,
	DateOnly? TargetDate,
	decimal? Weight,
	int DisplayOrder);

public sealed record UpdateGoalInput(
	string Title,
	string? Description,
	string? ExpectedResult,
	DateOnly? StartDate,
	DateOnly? TargetDate,
	decimal? Weight,
	int DisplayOrder);
