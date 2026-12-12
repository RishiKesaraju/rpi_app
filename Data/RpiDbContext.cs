using Microsoft.EntityFrameworkCore;
using RpiTracker.Api.Models;

namespace RpiTracker.Api.Data;

public class RpiDbContext : DbContext
{
    public RpiDbContext(DbContextOptions<RpiDbContext> options) : base(options)
    {
    }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Goal> Goals => Set<Goal>();
    public DbSet<MetricTier> MetricTiers => Set<MetricTier>();
    public DbSet<UpdateEntry> UpdateEntries => Set<UpdateEntry>();
    public DbSet<OneOnOneMeeting> Meetings => Set<OneOnOneMeeting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>()
            .HasOne(u => u.Manager)
            .WithMany(u => u.DirectReports)
            .HasForeignKey(u => u.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Goal>()
            .HasOne(g => g.Employee)
            .WithMany(u => u.Goals)
            .HasForeignKey(g => g.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MetricTier>()
            .HasOne(m => m.Goal)
            .WithMany(g => g.MetricTiers)
            .HasForeignKey(m => m.GoalId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UpdateEntry>()
            .HasOne(e => e.Goal)
            .WithMany(g => g.UpdateEntries)
            .HasForeignKey(e => e.GoalId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<UpdateEntry>()
            .HasOne(e => e.CreatedBy)
            .WithMany()
            .HasForeignKey(e => e.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<UpdateEntry>()
            .HasOne(e => e.OneOnOneMeeting)
            .WithMany(m => m.UpdateEntries)
            .HasForeignKey(e => e.OneOnOneMeetingId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<OneOnOneMeeting>()
            .HasOne(m => m.Manager)
            .WithMany()
            .HasForeignKey(m => m.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OneOnOneMeeting>()
            .HasOne(m => m.Employee)
            .WithMany()
            .HasForeignKey(m => m.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Goal>().Property(g => g.Status).HasConversion<string>();
        modelBuilder.Entity<Goal>().Property(g => g.Priority).HasConversion<string>();
        modelBuilder.Entity<MetricTier>().Property(m => m.Level).HasConversion<string>();
        modelBuilder.Entity<UpdateEntry>().Property(e => e.EntryType).HasConversion<string>();
    }
}
