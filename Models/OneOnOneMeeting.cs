namespace RpiTracker.Api.Models;

public class OneOnOneMeeting
{
    public int Id { get; set; }
    public int ManagerId { get; set; }
    public AppUser? Manager { get; set; }
    public int EmployeeId { get; set; }
    public AppUser? Employee { get; set; }

    public DateTime MeetingDate { get; set; } = DateTime.Now;
    public bool IsCompleted { get; set; }
    public string Notes { get; set; } = string.Empty;

    public List<UpdateEntry> UpdateEntries { get; set; } = new();
}
