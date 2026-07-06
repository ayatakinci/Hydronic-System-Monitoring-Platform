using Microsoft.EntityFrameworkCore;

namespace Telemetry.Api.Data;

public class TelemetryDbContext(DbContextOptions<TelemetryDbContext> options) : DbContext(options)
{
    public DbSet<Reading> Readings => Set<Reading>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Reading>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.DeviceId).IsRequired().HasMaxLength(100);
            entity.Property(r => r.Zone).IsRequired().HasMaxLength(100);
            entity.HasIndex(r => new { r.DeviceId, r.RecordedAtUtc });
        });
    }
}
