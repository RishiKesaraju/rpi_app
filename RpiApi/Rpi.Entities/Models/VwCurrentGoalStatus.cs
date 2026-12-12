using System;
using System.Collections.Generic;

namespace Rpi.Entities.Models;

public partial class VwCurrentGoalStatus
{
    public long GoalId { get; set; }

    public int FiscalYearId { get; set; }

    public int EmployeeUserId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? ExpectedResult { get; set; }

    public DateOnly? TargetDate { get; set; }

    public decimal? Weight { get; set; }

    public long? GoalUpdateId { get; set; }

    public byte? GoalStatusId { get; set; }

    public string? StatusCode { get; set; }

    public string? StatusName { get; set; }

    public string? Progress { get; set; }

    public string? Issues { get; set; }

    public string? NextSteps { get; set; }

    public decimal? PercentComplete { get; set; }

    public DateTime? LastUpdatedAt { get; set; }

    public int? UpdatedByUserId { get; set; }
}
