using System;
using System.Collections.Generic;

namespace Rpi.Entities.Models;

public partial class GoalUpdate
{
    public long GoalUpdateId { get; set; }

    public long GoalId { get; set; }

    public int UpdatedByUserId { get; set; }

    public byte GoalStatusId { get; set; }

    public string? Progress { get; set; }

    public string? Issues { get; set; }

    public string? NextSteps { get; set; }

    public decimal? PercentComplete { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Goal Goal { get; set; } = null!;

    public virtual GoalStatus GoalStatus { get; set; } = null!;

    public virtual ICollection<MeetingGoalReview> MeetingGoalReviews { get; set; } = new List<MeetingGoalReview>();

    public virtual User UpdatedByUser { get; set; } = null!;
}
