using System;
using System.Collections.Generic;

namespace Rpi.Entities.Models;

public partial class Goal
{
    public long GoalId { get; set; }

    public int FiscalYearId { get; set; }

    public int EmployeeUserId { get; set; }

    public int CreatedByUserId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? ExpectedResult { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? TargetDate { get; set; }

    public decimal? Weight { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<ActionItem> ActionItems { get; set; } = new List<ActionItem>();

    public virtual User CreatedByUser { get; set; } = null!;

    public virtual User EmployeeUser { get; set; } = null!;

    public virtual FiscalYear FiscalYear { get; set; } = null!;

    public virtual ICollection<GoalUpdate> GoalUpdates { get; set; } = new List<GoalUpdate>();

    public virtual ICollection<MeetingGoalReview> MeetingGoalReviews { get; set; } = new List<MeetingGoalReview>();
}
