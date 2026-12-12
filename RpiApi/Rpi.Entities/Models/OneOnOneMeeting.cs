using System;
using System.Collections.Generic;

namespace Rpi.Entities.Models;

public partial class OneOnOneMeeting
{
    public long MeetingId { get; set; }

    public int FiscalYearId { get; set; }

    public int EmployeeUserId { get; set; }

    public int ManagerUserId { get; set; }

    public DateTime ScheduledAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public string? MeetingNotes { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<ActionItem> ActionItems { get; set; } = new List<ActionItem>();

    public virtual User EmployeeUser { get; set; } = null!;

    public virtual FiscalYear FiscalYear { get; set; } = null!;

    public virtual User ManagerUser { get; set; } = null!;

    public virtual ICollection<MeetingGoalReview> MeetingGoalReviews { get; set; } = new List<MeetingGoalReview>();
}
