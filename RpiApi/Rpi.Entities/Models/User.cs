using System;
using System.Collections.Generic;

namespace Rpi.Entities.Models;

public partial class User
{
    public virtual UserCredential? UserCredential { get; set; }
    public int UserId { get; set; }

    public string? EmployeeNumber { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? JobTitle { get; set; }

    public string? Department { get; set; }

    public int? ManagerUserId { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<ActionItem> ActionItems { get; set; } = new List<ActionItem>();

    public virtual ICollection<Goal> GoalCreatedByUsers { get; set; } = new List<Goal>();

    public virtual ICollection<Goal> GoalEmployeeUsers { get; set; } = new List<Goal>();

    public virtual ICollection<GoalUpdate> GoalUpdates { get; set; } = new List<GoalUpdate>();

    public virtual ICollection<User> InverseManagerUser { get; set; } = new List<User>();

    public virtual User? ManagerUser { get; set; }

    public virtual ICollection<OneOnOneMeeting> OneOnOneMeetingEmployeeUsers { get; set; } = new List<OneOnOneMeeting>();

    public virtual ICollection<OneOnOneMeeting> OneOnOneMeetingManagerUsers { get; set; } = new List<OneOnOneMeeting>();
}
