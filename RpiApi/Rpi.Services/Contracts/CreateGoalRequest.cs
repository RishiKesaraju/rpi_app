using System.ComponentModel.DataAnnotations;

namespace Rpi.Services.Contracts;

public sealed record CreateGoalRequest
{
    [Required]
    public int FiscalYearId { get; init; }

    /// <summary>Employee the goal is for. Defaults to the current user; managers may target a direct report.</summary>
    public int? EmployeeUserId { get; init; }

    [Required, StringLength(250, MinimumLength = 1)]
    public string Title { get; init; } = string.Empty;

    public string? Description { get; init; }

    public string? ExpectedResult { get; init; }

    public DateOnly? StartDate { get; init; }

    public DateOnly? TargetDate { get; init; }

    [Range(0.01, 999.99)]
    public decimal? Weight { get; init; }

    [Range(0, int.MaxValue)]
    public int DisplayOrder { get; init; }
}
