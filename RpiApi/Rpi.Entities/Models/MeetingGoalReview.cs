using System;
using System.Collections.Generic;

namespace Rpi.Entities.Models;

public partial class MeetingGoalReview
{
    public long MeetingGoalReviewId { get; set; }

    public long MeetingId { get; set; }

    public long GoalId { get; set; }

    public long? GoalUpdateId { get; set; }

    public string? ManagerNotes { get; set; }

    public string? AgreedNextSteps { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Goal Goal { get; set; } = null!;

    public virtual GoalUpdate? GoalUpdate { get; set; }

    public virtual OneOnOneMeeting Meeting { get; set; } = null!;
}
