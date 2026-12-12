using System.ComponentModel.DataAnnotations;

namespace Rpi.Services.Contracts;

public sealed record UpdateGoalRequest
{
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
