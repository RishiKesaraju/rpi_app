using System;
using System.Collections.Generic;

namespace Rpi.Entities.Models;

public partial class ActionItem
{
    public long ActionItemId { get; set; }

    public long MeetingId { get; set; }

    public long? GoalId { get; set; }

    public int AssignedToUserId { get; set; }

    public string Description { get; set; } = null!;

    public DateOnly? DueDate { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime? CompletedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User AssignedToUser { get; set; } = null!;

    public virtual Goal? Goal { get; set; }

    public virtual OneOnOneMeeting Meeting { get; set; } = null!;
}
