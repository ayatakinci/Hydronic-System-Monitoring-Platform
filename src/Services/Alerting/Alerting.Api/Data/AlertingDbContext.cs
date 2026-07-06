using Microsoft.EntityFrameworkCore;

namespace Alerting.Api.Data;

public class AlertingDbContext(DbContextOptions<AlertingDbContext> options) : DbContext(options)
{
    public DbSet<Alert> Alerts => Set<Alert>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Alert>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.DeviceId).IsRequired().HasMaxLength(100);
            entity.Property(a => a.Zone).IsRequired().HasMaxLength(100);
            entity.Property(a => a.Message).IsRequired().HasMaxLength(500);
            entity.HasIndex(a => new { a.DeviceId, a.Type, a.IsActive });
        });
    }
}
