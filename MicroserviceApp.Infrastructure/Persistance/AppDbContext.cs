using MicroserviceApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceApp.Infrastructure.Persistance
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

        public DbSet<ProductEntity> Products { get; set; }
        public DbSet<SupplierEntity> Suppliers { get; set; }
        public DbSet<CategoryEntity> Categories { get; set; }
        public DbSet<StockInEntity> StockIn { get; set; }
        public DbSet<StockOutEntity> StockOut { get; set; }
        public DbSet<UserEntity> Users { get; set; }
        public DbSet<RoleEntity> Roles { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //category
            modelBuilder.Entity<CategoryEntity>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
                entity.HasIndex(c => c.Name).IsUnique();

                for (int a = 1; a <= 50; a++)
                {
                    entity.HasData(new
                    {
                        Id = Guid.Parse($"b1c2d3e4-0001-0001-0001-{a.ToString("D12")}"),
                        Name = $"Category {a}",
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    });
                }
            });

            //product
            modelBuilder.Entity<ProductEntity>(entity =>
            {
                entity.HasOne(p => p.Category)
                      .WithMany(c => c.Products)
                      .HasForeignKey(p => p.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(p => p.Code)
                    .IsUnique();

                entity.Property(p => p.Price)
                    .HasPrecision(18, 2);

                entity.Property(p => p.SellPrice)
                    .HasPrecision(18, 2);

                for (int a = 1; a <= 50; a++)
                {
                    entity.HasData(new
                    {
                        Id = Guid.Parse($"c1d2e3f4-0001-0001-0001-{a.ToString("D12")}"),
                        CategoryId = Guid.Parse($"b1c2d3e4-0001-0001-0001-{a.ToString("D12")}"),
                        Code = $"P{a:000}",
                        Name = $"Product {a}",
                        Description = $"Description for Product {a}",
                        Price = 10.00m + a,
                        SellPrice = 15.00m + a,
                        Stock = 0,
                        ReserveStock = 0,
                        MinStock = 5 + a,
                        Unit = "pcs",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    });
                }
            });

            modelBuilder.Entity<StockInEntity>(entity =>
            {
                entity.HasOne(s => s.Product)
                      .WithMany(p => p.StockIn)
                      .HasForeignKey(s => s.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);

            });

            modelBuilder.Entity<StockInEntity>(entity =>
            {
                entity.HasOne(s => s.Supplier)
                      .WithMany(sup => sup.StockIn)
                      .HasForeignKey(s => s.SupplierId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<StockOutEntity>(entity =>
            {
                entity.HasOne(s => s.Product)
                      .WithMany(p => p.StockOut)
                      .HasForeignKey(s => s.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Role
            var seededAt = new DateTime(2025, 4, 2, 0, 0, 0, DateTimeKind.Utc);
            modelBuilder.Entity<RoleEntity>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Name).IsRequired().HasMaxLength(50);
                entity.HasIndex(r => r.Name).IsUnique();

                entity.HasData(
                    new
                    {
                        Id = Guid.Parse("a1b2c3d4-0001-0001-0001-000000000001"),
                        Name = "Admin",
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new
                    {
                        Id = Guid.Parse("a1b2c3d4-0003-0003-0003-000000000003"),
                        Name = "Staff",
                        CreatedAt = seededAt,
                        UpdatedAt = seededAt
                    }
                );
            });

            // User
            modelBuilder.Entity<UserEntity>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Name).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(100);
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.PasswordHash).IsRequired();

                entity.HasOne(u => u.Role)
                    .WithMany(r => r.Users)
                    .HasForeignKey(u => u.RoleId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Supplier
            modelBuilder.Entity<SupplierEntity>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.Property(s => s.Name).IsRequired().HasMaxLength(100);
                entity.Property(s => s.Email).HasMaxLength(100);
                entity.Property(s => s.Phone).HasMaxLength(20);
                entity.Property(s => s.Address).HasMaxLength(200);

                for (int a = 1; a <= 50; a++)
                {
                    entity.HasData(new
                    {
                        Id = Guid.Parse($"d1e2f3a4-0001-0001-0001-{a.ToString("D12")}"),
                        Name = $"Supplier {a}",
                        Phone = $"0812345678{a:00}",
                        Email = $"supplier_{a}@gmail.com",
                        Address = $"Address for Supplier {a}",
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    });
                }
            });
        }
    }
}
