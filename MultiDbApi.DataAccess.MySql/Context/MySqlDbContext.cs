using Microsoft.EntityFrameworkCore;
using MultiDbApi.DataAccess.Common.Context;

namespace MultiDbApi.DataAccess.MySql.Context;

public class MySqlDbContext : BaseApplicationDbContext
{
    public MySqlDbContext(DbContextOptions<MySqlDbContext> options)
        : base(options)
    {
    }

    protected override void ConfigureEntities(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Core.Entities.Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            // MySQL: Let the application handle timestamps instead of database defaults
            entity.Property(e => e.CreatedAt).HasColumnType("datetime(6)");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime(6)");
            entity.HasIndex(e => e.Name).IsUnique();
        });

        modelBuilder.Entity<Core.Entities.Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Price).HasPrecision(18, 2);
            entity.Property(e => e.SKU).IsRequired().HasMaxLength(50);
            // MySQL: Let the application handle timestamps instead of database defaults
            entity.Property(e => e.CreatedAt).HasColumnType("datetime(6)");
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime(6)");
            entity.HasIndex(e => e.SKU).IsUnique();
            
            entity.HasOne(e => e.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}