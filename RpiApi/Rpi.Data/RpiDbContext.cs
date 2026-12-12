
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Rpi.Entities.Models;

namespace Rpi.Data;

public partial class RpiDbContext : DbContext
{
    public RpiDbContext(DbContextOptions<RpiDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ActionItem> ActionItems { get; set; }

    public virtual DbSet<FiscalYear> FiscalYears { get; set; }

    public virtual DbSet<Goal> Goals { get; set; }

    public virtual DbSet<GoalStatus> GoalStatuses { get; set; }

    public virtual DbSet<GoalUpdate> GoalUpdates { get; set; }

    public virtual DbSet<MeetingGoalReview> MeetingGoalReviews { get; set; }

    public virtual DbSet<OneOnOneMeeting> OneOnOneMeetings { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserCredential> UserCredentials { get; set; }

    public virtual DbSet<VwCurrentGoalStatus> VwCurrentGoalStatuses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ActionItem>(entity =>
        {
            entity.HasKey(e => e.ActionItemId).HasName("PK__ActionIt__56285AB23C4F96C4");

            entity.HasIndex(e => new { e.AssignedToUserId, e.IsCompleted }, "IX_ActionItems_AssignedTo");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Description).HasMaxLength(1000);

            entity.HasOne(d => d.AssignedToUser).WithMany(p => p.ActionItems)
                .HasForeignKey(d => d.AssignedToUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ActionItems_AssignedTo");

            entity.HasOne(d => d.Goal).WithMany(p => p.ActionItems)
                .HasForeignKey(d => d.GoalId)
                .HasConstraintName("FK_ActionItems_Goal");

            entity.HasOne(d => d.Meeting).WithMany(p => p.ActionItems)
                .HasForeignKey(d => d.MeetingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ActionItems_Meeting");
        });

        modelBuilder.Entity<FiscalYear>(entity =>
        {
            entity.HasKey(e => e.FiscalYearId).HasName("PK__FiscalYe__A4E480EF2B40FFD3");

            entity.HasIndex(e => e.Name, "UQ_FiscalYears_Name").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Goal>(entity =>
        {
            entity.HasKey(e => e.GoalId).HasName("PK__Goals__8A4FFFD14543A762");

            entity.HasIndex(e => new { e.EmployeeUserId, e.FiscalYearId }, "IX_Goals_Employee_FiscalYear");

            entity.HasIndex(e => e.FiscalYearId, "IX_Goals_FiscalYear");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Title).HasMaxLength(250);
            entity.Property(e => e.Weight).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.GoalCreatedByUsers)
                .HasForeignKey(d => d.CreatedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Goals_CreatedBy");

            entity.HasOne(d => d.EmployeeUser).WithMany(p => p.GoalEmployeeUsers)
                .HasForeignKey(d => d.EmployeeUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Goals_Employee");

            entity.HasOne(d => d.FiscalYear).WithMany(p => p.Goals)
                .HasForeignKey(d => d.FiscalYearId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Goals_FiscalYear");
        });

        modelBuilder.Entity<GoalStatus>(entity =>
        {
            entity.HasKey(e => e.GoalStatusId).HasName("PK__GoalStat__2CDC179F5E492AC1");

            entity.HasIndex(e => e.Code, "UQ_GoalStatuses_Code").IsUnique();

            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Description).HasMaxLength(250);
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<GoalUpdate>(entity =>
        {
            entity.HasKey(e => e.GoalUpdateId).HasName("PK__GoalUpda__06DE968D30820DE3");

            entity.HasIndex(e => new { e.GoalId, e.CreatedAt }, "IX_GoalUpdates_Goal_CreatedAt").IsDescending(false, true);

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.PercentComplete).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Goal).WithMany(p => p.GoalUpdates)
                .HasForeignKey(d => d.GoalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GoalUpdates_Goal");

            entity.HasOne(d => d.GoalStatus).WithMany(p => p.GoalUpdates)
                .HasForeignKey(d => d.GoalStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GoalUpdates_Status");

            entity.HasOne(d => d.UpdatedByUser).WithMany(p => p.GoalUpdates)
                .HasForeignKey(d => d.UpdatedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GoalUpdates_User");
        });

        modelBuilder.Entity<MeetingGoalReview>(entity =>
        {
            entity.HasKey(e => e.MeetingGoalReviewId).HasName("PK__MeetingG__A1B502D0B5B00B20");

            entity.HasIndex(e => new { e.MeetingId, e.GoalId }, "UQ_MeetingGoalReviews").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Goal).WithMany(p => p.MeetingGoalReviews)
                .HasForeignKey(d => d.GoalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MeetingGoalReviews_Goal");

            entity.HasOne(d => d.GoalUpdate).WithMany(p => p.MeetingGoalReviews)
                .HasForeignKey(d => d.GoalUpdateId)
                .HasConstraintName("FK_MeetingGoalReviews_Update");

            entity.HasOne(d => d.Meeting).WithMany(p => p.MeetingGoalReviews)
                .HasForeignKey(d => d.MeetingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MeetingGoalReviews_Meeting");
        });

        modelBuilder.Entity<OneOnOneMeeting>(entity =>
        {
            entity.HasKey(e => e.MeetingId).HasName("PK__OneOnOne__E9F9E94C0D742CBD");

            entity.HasIndex(e => new { e.EmployeeUserId, e.ScheduledAt }, "IX_OneOnOne_Employee_Date").IsDescending(false, true);

            entity.HasIndex(e => new { e.ManagerUserId, e.ScheduledAt }, "IX_OneOnOne_Manager_Date").IsDescending(false, true);

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.EmployeeUser).WithMany(p => p.OneOnOneMeetingEmployeeUsers)
                .HasForeignKey(d => d.EmployeeUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OneOnOne_Employee");

            entity.HasOne(d => d.FiscalYear).WithMany(p => p.OneOnOneMeetings)
                .HasForeignKey(d => d.FiscalYearId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OneOnOne_FiscalYear");

            entity.HasOne(d => d.ManagerUser).WithMany(p => p.OneOnOneMeetingManagerUsers)
                .HasForeignKey(d => d.ManagerUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OneOnOne_Manager");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4C7D9C0922");

            entity.HasIndex(e => e.ManagerUserId, "IX_Users_ManagerUserId");

            entity.HasIndex(e => e.Email, "UQ_Users_Email").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Department).HasMaxLength(150);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.EmployeeNumber).HasMaxLength(50);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.JobTitle).HasMaxLength(150);
            entity.Property(e => e.LastName).HasMaxLength(100);

            entity.HasOne(d => d.ManagerUser).WithMany(p => p.InverseManagerUser)
                .HasForeignKey(d => d.ManagerUserId)
                .HasConstraintName("FK_Users_Manager");
        });

        modelBuilder.Entity<UserCredential>(entity =>
        {
            entity.HasKey(e => e.UserCredentialId).HasName("PK_UserCredentials");

            entity.HasIndex(e => e.UserId, "UQ_UserCredentials_UserId").IsUnique();

            entity.Property(e => e.FailedLoginAttempt).HasDefaultValue(0);

            entity.Property(e => e.PasswordChangedAt)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.Property(e => e.PasswordHash).HasMaxLength(256);

            entity.Property(e => e.PasswordSalt).HasMaxLength(128);

            entity.HasOne(d => d.User)
                .WithOne(p => p.UserCredential)
                .HasForeignKey<UserCredential>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserCredentials_User");
        });

        modelBuilder.Entity<VwCurrentGoalStatus>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_CurrentGoalStatus");

            entity.Property(e => e.PercentComplete).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.StatusCode)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.StatusName).HasMaxLength(50);
            entity.Property(e => e.Title).HasMaxLength(250);
            entity.Property(e => e.Weight).HasColumnType("decimal(5, 2)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
