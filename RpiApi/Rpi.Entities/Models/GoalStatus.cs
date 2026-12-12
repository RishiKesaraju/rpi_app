using System;
using System.Collections.Generic;

namespace Rpi.Entities.Models;

public partial class GoalStatus
{
    public byte GoalStatusId { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public byte SortOrder { get; set; }

    public virtual ICollection<GoalUpdate> GoalUpdates { get; set; } = new List<GoalUpdate>();
}
