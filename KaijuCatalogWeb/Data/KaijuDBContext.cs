
using KaijuCatalogWeb.Domain;
using Microsoft.EntityFrameworkCore;

namespace KaijuCatalogWeb.Data;

public class KaijuDbContext : DbContext
{
    public KaijuDbContext(DbContextOptions<KaijuDbContext> options)
        : base(options)
    {
    }

    public DbSet<Kaiju> Kaijus => Set<Kaiju>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Kaiju>(entity =>
        {
            entity.HasKey(k => k.Id);

            entity.Property(k => k.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(k => k.ThreatLevel)
                .IsRequired()
                .HasMaxLength(20);
        });
    }
}
