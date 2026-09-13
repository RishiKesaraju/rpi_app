namespace RpiTracker.Api.Models;

public class UpdateEntry
{
    public int Id { get; set; }
    public int GoalId { get; set; }
    public Goal? Goal { get; set; }

    public UpdateEntryType EntryType { get; set; }
    public string Notes { get; set; } = string.Empty;
    public DateTime EntryDate { get; set; } = DateTime.Now;

    public int CreatedByUserId { get; set; }
    public AppUser? CreatedBy { get; set; }

    public int? OneOnOneMeetingId { get; set; }
    public OneOnOneMeeting? OneOnOneMeeting { get; set; }
}
