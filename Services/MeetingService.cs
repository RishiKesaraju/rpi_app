using Microsoft.EntityFrameworkCore;
using RpiTracker.Api.Data;
using RpiTracker.Api.Models;

namespace RpiTracker.Api.Services;

public interface IMeetingService
{
    Task<List<OneOnOneMeeting>> GetMeetingsAsync(int managerId, int employeeId);
    Task<OneOnOneMeeting> CreateMeetingAsync(OneOnOneMeeting meeting);
    Task CompleteMeetingAsync(int meetingId);
}

public class MeetingService : IMeetingService
{
    private readonly RpiDbContext _db;

    public MeetingService(RpiDbContext db)
    {
        _db = db;
    }

    public async Task<List<OneOnOneMeeting>> GetMeetingsAsync(int managerId, int employeeId) =>
        await _db.Meetings
            .Where(m => m.ManagerId == managerId && m.EmployeeId == employeeId)
            .OrderByDescending(m => m.MeetingDate)
            .ToListAsync();

    public async Task<OneOnOneMeeting> CreateMeetingAsync(OneOnOneMeeting meeting)
    {
        _db.Meetings.Add(meeting);
        await _db.SaveChangesAsync();
        return meeting;
    }

    public async Task CompleteMeetingAsync(int meetingId)
    {
        var meeting = await _db.Meetings.FindAsync(meetingId);
        if (meeting is null) return;
        meeting.IsCompleted = true;
        await _db.SaveChangesAsync();
    }
}
