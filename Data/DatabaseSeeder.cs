using RpiTracker.Api.Models;
using RpiTracker.Api.Services;

namespace RpiTracker.Api.Data;

/// <summary>
/// Seeds a small fictional org chart and FY26 goals the first time the API runs,
/// so there's data to test against in Swagger right away.
/// </summary>
public static class DatabaseSeeder
{
    public const string DemoPassword = "Password123!";

    public static void SeedIfEmpty(RpiDbContext db)
    {
        if (db.Users.Any()) return;

        var (hash, salt) = AuthService.HashPassword(DemoPassword);

        var jordan = new AppUser { FullName = "Jordan Blake", Title = "VP of Operations", Email = "jordan@example.com", PasswordHash = hash, PasswordSalt = salt };
        var sam = new AppUser { FullName = "Sam Rivera", Title = "Marketing Manager", Email = "sam@example.com", Manager = jordan, PasswordHash = hash, PasswordSalt = salt };
        var casey = new AppUser { FullName = "Casey Nguyen", Title = "Marketing Specialist", Email = "casey@example.com", Manager = sam, PasswordHash = hash, PasswordSalt = salt };

        db.Users.AddRange(jordan, sam, casey);
        db.SaveChanges();

        var goal = new Goal
        {
            EmployeeId = casey.Id,
            GoalNumber = "2.1",
            Description = "Launch the refreshed email newsletter template and grow subscriber engagement.",
            FiscalYear = 2026,
            Status = GoalStatus.OnTrack,
            Priority = GoalPriority.Medium,
            TargetDate = new DateTime(2026, 6, 30),
            CreatedDate = new DateTime(2026, 4, 10),
            MetricTiers = new List<MetricTier>
            {
                new() { Level = MetricTierLevel.Distinction, Criteria = "25%+ open rate achieved and template launched by May 15, 2026." },
                new() { Level = MetricTierLevel.Successful, Criteria = "20%+ open rate achieved and template launched by June 1, 2026." },
                new() { Level = MetricTierLevel.Progressing, Criteria = "Template launched by June 30, 2026 with baseline metrics captured." },
                new() { Level = MetricTierLevel.Insufficient, Criteria = "Template not launched by June 30, 2026." }
            },
            UpdateEntries = new List<UpdateEntry>
            {
                new()
                {
                    EntryType = UpdateEntryType.Progress,
                    Notes = "Template design approved; first send went out this week.",
                    EntryDate = DateTime.Now.AddDays(-2),
                    CreatedByUserId = casey.Id
                }
            }
        };

        db.Goals.Add(goal);
        db.SaveChanges();
    }
}
