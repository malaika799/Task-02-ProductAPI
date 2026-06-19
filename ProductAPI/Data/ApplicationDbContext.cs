using Microsoft.EntityFrameworkCore;
using ProductAPI.Models;

namespace ProductAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Products");
                entity.HasKey(p => p.ProductId);

                entity.Property(p => p.Name)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(p => p.Description)
                      .HasMaxLength(500);

                entity.Property(p => p.Price)
                      .HasColumnType("decimal(18,2)")
                      .IsRequired();

                entity.Property(p => p.Quantity)
                      .IsRequired();

                entity.Property(p => p.Category)
                      .HasMaxLength(100);

                entity.Property(p => p.IsActive)
                      .HasDefaultValue(true);

                entity.Property(p => p.CreatedAt)
                      .HasDefaultValueSql("GETDATE()");

                // Seed data so the API has something to return immediately
                entity.HasData(
                    new Product
                    {
                        ProductId = 1,
                        Name = "Wireless Mouse",
                        Description = "Ergonomic wireless mouse with USB receiver",
                        Price = 1499.00m,
                        Quantity = 50,
                        Category = "Electronics",
                        IsActive = true,
                        CreatedAt = new DateTime(2026, 1, 1)
                    },
                    new Product
                    {
                        ProductId = 2,
                        Name = "Mechanical Keyboard",
                        Description = "RGB backlit mechanical keyboard, blue switches",
                        Price = 4999.00m,
                        Quantity = 30,
                        Category = "Electronics",
                        IsActive = true,
                        CreatedAt = new DateTime(2026, 1, 1)
                    },
                    new Product
                    {
                        ProductId = 3,
                        Name = "Notebook A5",
                        Description = "200-page ruled notebook",
                        Price = 150.00m,
                        Quantity = 200,
                        Category = "Stationery",
                        IsActive = true,
                        CreatedAt = new DateTime(2026, 1, 1)
                    }
                );
            });
        }
    }
}
