using Microsoft.EntityFrameworkCore;
using PhoneForwardAPI.Models;

namespace PhoneForwardAPI.Data;

/// <summary>
/// Database context for the Phone Forward application
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Phone forward records
    /// </summary>
    public DbSet<PhoneForward> PhoneForwards { get; set; }
    
    /// <summary>
    /// Audit log entries
    /// </summary>
    public DbSet<AuditLog> AuditLogs { get; set; }
    
    /// <summary>
    /// Error notification records
    /// </summary>
    public DbSet<ErrorNotification> ErrorNotifications { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure PhoneForward entity
        modelBuilder.Entity<PhoneForward>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.OracleNumber);
            entity.HasIndex(e => e.PhoneNumber);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.ScheduledUnforwardAt);
            entity.HasIndex(e => new { e.Status, e.ScheduledUnforwardAt })
                .HasDatabaseName("IX_PhoneForwards_Status_ScheduledUnforwardAt");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");
            
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("GETUTCDATE()");
        });

        // Configure AuditLog entity
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.PhoneForwardId);
            entity.HasIndex(e => e.PerformedAt);
            entity.HasIndex(e => e.Action);

            entity.HasOne(e => e.PhoneForward)
                .WithMany(pf => pf.AuditLogs)
                .HasForeignKey(e => e.PhoneForwardId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.PerformedAt)
                .HasDefaultValueSql("GETUTCDATE()");
        });

        // Configure ErrorNotification entity
        modelBuilder.Entity<ErrorNotification>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.PhoneForwardId);
            entity.HasIndex(e => e.ResolvedAt);
            entity.HasIndex(e => new { e.ResolvedAt, e.NotificationSent })
                .HasDatabaseName("IX_ErrorNotifications_ResolvedAt_NotificationSent");

            entity.HasOne(e => e.PhoneForward)
                .WithMany(pf => pf.ErrorNotifications)
                .HasForeignKey(e => e.PhoneForwardId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");
        });
    }
}

