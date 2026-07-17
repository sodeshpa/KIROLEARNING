using D4HSE.Core.Entities;
using D4HSE.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace D4HSE.Infrastructure.Data;

public class HseDbContext : DbContext
{
    public HseDbContext(DbContextOptions<HseDbContext> options) : base(options) { }

    public DbSet<Site> Sites => Set<Site>();
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<CriticalBarrier> CriticalBarriers => Set<CriticalBarrier>();
    public DbSet<BarrierHealthObservation> BarrierHealthObservations => Set<BarrierHealthObservation>();
    public DbSet<Incident> Incidents => Set<Incident>();
    public DbSet<NearMiss> NearMisses => Set<NearMiss>();
    public DbSet<MaintenanceRecord> MaintenanceRecords => Set<MaintenanceRecord>();
    public DbSet<RiskItem> RiskItems => Set<RiskItem>();
    public DbSet<ComplianceRecord> ComplianceRecords => Set<ComplianceRecord>();
    public DbSet<DataQualityLog> DataQualityLogs => Set<DataQualityLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Site
        modelBuilder.Entity<Site>(e =>
        {
            e.HasKey(s => s.SiteId);
            e.Property(s => s.SiteName).IsRequired().HasMaxLength(200);
            e.Property(s => s.Region).HasMaxLength(100);
            e.Property(s => s.Country).HasMaxLength(100);
        });

        // Asset
        modelBuilder.Entity<Asset>(e =>
        {
            e.HasKey(a => a.AssetId);
            e.Property(a => a.AssetName).IsRequired().HasMaxLength(200);
            e.Property(a => a.AssetType).HasMaxLength(100);
            e.HasOne(a => a.Site)
             .WithMany(s => s.Assets)
             .HasForeignKey(a => a.SiteId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // CriticalBarrier
        modelBuilder.Entity<CriticalBarrier>(e =>
        {
            e.HasKey(b => b.BarrierId);
            e.Property(b => b.BarrierName).IsRequired().HasMaxLength(200);
            e.Property(b => b.BarrierType).HasMaxLength(100);
            e.HasOne(b => b.Site)
             .WithMany(s => s.Barriers)
             .HasForeignKey(b => b.SiteId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(b => b.Asset)
             .WithMany(a => a.Barriers)
             .HasForeignKey(b => b.AssetId)
             .OnDelete(DeleteBehavior.SetNull)
             .IsRequired(false);
        });

        // BarrierHealthObservation
        modelBuilder.Entity<BarrierHealthObservation>(e =>
        {
            e.HasKey(o => o.ObservationId);
            e.Property(o => o.RagStatus).HasConversion<string>();
            e.Property(o => o.DataQualityStatus).HasConversion<string>();
            e.Property(o => o.ConditionScore).HasPrecision(5, 2);
            e.Property(o => o.SourceCategory).HasMaxLength(100);
            e.HasOne(o => o.Barrier)
             .WithMany(b => b.HealthObservations)
             .HasForeignKey(o => o.BarrierId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // Incident
        modelBuilder.Entity<Incident>(e =>
        {
            e.HasKey(i => i.IncidentId);
            e.Property(i => i.Severity).HasConversion<string>();
            e.Property(i => i.DataQualityStatus).HasConversion<string>();
            e.Property(i => i.IncidentType).HasMaxLength(100);
            e.HasOne(i => i.Site)
             .WithMany(s => s.Incidents)
             .HasForeignKey(i => i.SiteId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(i => i.Asset)
             .WithMany()
             .HasForeignKey(i => i.AssetId)
             .OnDelete(DeleteBehavior.SetNull)
             .IsRequired(false);
        });

        // NearMiss
        modelBuilder.Entity<NearMiss>(e =>
        {
            e.HasKey(n => n.NearMissId);
            e.Property(n => n.PotentialSeverity).HasConversion<string>();
            e.Property(n => n.DataQualityStatus).HasConversion<string>();
            e.HasOne(n => n.Site)
             .WithMany(s => s.NearMisses)
             .HasForeignKey(n => n.SiteId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(n => n.Asset)
             .WithMany()
             .HasForeignKey(n => n.AssetId)
             .OnDelete(DeleteBehavior.SetNull)
             .IsRequired(false);
        });

        // MaintenanceRecord
        modelBuilder.Entity<MaintenanceRecord>(e =>
        {
            e.HasKey(m => m.MaintenanceId);
            e.Property(m => m.ActivityType).HasMaxLength(200);
            e.Property(m => m.Outcome).HasMaxLength(200);
            e.Property(m => m.DataQualityStatus).HasConversion<string>();
            e.HasOne(m => m.Asset)
             .WithMany(a => a.MaintenanceRecords)
             .HasForeignKey(m => m.AssetId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(m => m.Site)
             .WithMany()
             .HasForeignKey(m => m.SiteId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // RiskItem
        modelBuilder.Entity<RiskItem>(e =>
        {
            e.HasKey(r => r.RiskId);
            e.Property(r => r.Severity).HasConversion<string>();
            e.Property(r => r.Status).HasConversion<string>();
            e.Property(r => r.RiskDescription).HasMaxLength(500);
            e.HasOne(r => r.Site)
             .WithMany(s => s.RiskItems)
             .HasForeignKey(r => r.SiteId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(r => r.Asset)
             .WithMany()
             .HasForeignKey(r => r.AssetId)
             .OnDelete(DeleteBehavior.SetNull)
             .IsRequired(false);
            e.HasOne(r => r.Barrier)
             .WithMany()
             .HasForeignKey(r => r.BarrierId)
             .OnDelete(DeleteBehavior.SetNull)
             .IsRequired(false);
        });

        // ComplianceRecord
        modelBuilder.Entity<ComplianceRecord>(e =>
        {
            e.HasKey(c => c.ComplianceId);
            e.Property(c => c.Status).HasConversion<string>();
            e.HasOne(c => c.Site)
             .WithMany(s => s.ComplianceRecords)
             .HasForeignKey(c => c.SiteId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // DataQualityLog
        modelBuilder.Entity<DataQualityLog>(e =>
        {
            e.HasKey(d => d.LogId);
            e.Property(d => d.SourceCategory).HasMaxLength(100);
            e.Property(d => d.FieldName).HasMaxLength(100);
            e.Property(d => d.IssueDescription).HasMaxLength(500);
        });
    }
}
