namespace RpiTracker.Api.Models;

public class AppUser
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;
    public string PasswordSalt { get; set; } = string.Empty;

    public int? ManagerId { get; set; }
    public AppUser? Manager { get; set; }

    public List<AppUser> DirectReports { get; set; } = new();
    public List<Goal> Goals { get; set; } = new();

    public string Initials =>
        string.Concat(FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p[0])).ToUpperInvariant();
}
