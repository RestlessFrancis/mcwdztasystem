using Microsoft.EntityFrameworkCore;
using McwdZta.Core.Entities;

namespace McwdZta.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<EdgeDevice> EdgeDevices => Set<EdgeDevice>();
    public DbSet<TelemetryPayload> TelemetryLogs => Set<TelemetryPayload>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
// Primary Key for Devices
    modelBuilder.Entity<EdgeDevice>()
        .HasKey(d => d.Id);

    // Primary Key for Telemetry logs
    modelBuilder.Entity<TelemetryPayload>()
        .HasKey(t => t.Id);

    // Ensure HardwareUid is unique for ZTA integrity
    modelBuilder.Entity<EdgeDevice>()
        .HasIndex(u => u.HardwareUid)
        .IsUnique();

    base.OnModelCreating(modelBuilder);
    }
}