using Microsoft.EntityFrameworkCore;
using MultiDbApi.Core.Entities;

namespace MultiDbApi.DataAccess.Context;

public class ApplicationDbContext : DbContext
{
    private readonly bool _isMySql;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
        _isMySql = Database.ProviderName?.Contains("MySql", StringComparison.OrdinalIgnoreCase) ?? false;
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var defaultDateSql = _isMySql ? "NOW()" : "GETDATE()";

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql(defaultDateSql);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql(defaultDateSql);
            entity.HasIndex(e => e.Name).IsUnique();
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Price).HasPrecision(18, 2);
            entity.Property(e => e.SKU).IsRequired().HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql(defaultDateSql);
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql(defaultDateSql);
            entity.HasIndex(e => e.SKU).IsUnique();
            
            entity.HasOne(e => e.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        var utcNow = DateTime.UtcNow;
        var categories = new[]
        {
            new Category { Id = 1, Name = "Electronics", Description = "Electronic devices and accessories", CreatedAt = utcNow, UpdatedAt = utcNow, IsActive = true },
            new Category { Id = 2, Name = "Clothing", Description = "Fashion and apparel", CreatedAt = utcNow, UpdatedAt = utcNow, IsActive = true },
            new Category { Id = 3, Name = "Books", Description = "Books and publications", CreatedAt = utcNow, UpdatedAt = utcNow, IsActive = true }
        };

        var products = new[]
        {
            new Product { Id = 1, Name = "Laptop", Description = "High-performance laptop", Price = 999.99m, StockQuantity = 50, SKU = "ELEC-001", CategoryId = 1, CreatedAt = utcNow, UpdatedAt = utcNow, IsActive = true },
            new Product { Id = 2, Name = "Smartphone", Description = "Latest model smartphone", Price = 699.99m, StockQuantity = 100, SKU = "ELEC-002", CategoryId = 1, CreatedAt = utcNow, UpdatedAt = utcNow, IsActive = true },
            new Product { Id = 3, Name = "T-Shirt", Description = "Cotton t-shirt", Price = 19.99m, StockQuantity = 200, SKU = "CLOTH-001", CategoryId = 2, CreatedAt = utcNow, UpdatedAt = utcNow, IsActive = true },
            new Product { Id = 4, Name = "Programming Book", Description = "Learn C# programming", Price = 49.99m, StockQuantity = 30, SKU = "BOOK-001", CategoryId = 3, CreatedAt = utcNow, UpdatedAt = utcNow, IsActive = true }
        };

        modelBuilder.Entity<Category>().HasData(categories);
        modelBuilder.Entity<Product>().HasData(products);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void UpdateTimestamps()
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.Entity is BaseEntity && (e.State == EntityState.Added || e.State == EntityState.Modified));

        foreach (var entry in entries)
        {
            var entity = (BaseEntity)entry.Entity;
            entity.UpdatedAt = DateTime.UtcNow;

            if (entry.State == EntityState.Added)
            {
                entity.CreatedAt = DateTime.UtcNow;
            }
        }
    }
}