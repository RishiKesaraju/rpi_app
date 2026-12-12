using System;
using System.Collections.Generic;

namespace Rpi.Entities.Models;

public partial class FiscalYear
{
    public int FiscalYearId { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Goal> Goals { get; set; } = new List<Goal>();

    public virtual ICollection<OneOnOneMeeting> OneOnOneMeetings { get; set; } = new List<OneOnOneMeeting>();
}
