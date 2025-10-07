using Microsoft.EntityFrameworkCore;
using CoffeeShopManagement.Domain.Entities;

namespace CoffeeShopManagement.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        // Tạo mapping giữa Product và Category.
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // // Quy định giá trị mặc định trong CreatedAt
            // modelBuilder.Entity<Category>()
            //     .Property(c => c.CreatedAt)
            //     .HasDefaultValueSql("CURRENT_TIMESTAMP");

            // modelBuilder.Entity<Product>()
            //     .Property(p => p.CreatedAt)
            //     .HasDefaultValueSql("CURRENT_TIMESTAMP");

            modelBuilder.Entity <Product>()
                .Property(p => p.Description)
                .HasColumnType("varchar(500)");

            // Quy định cột Price trong Product là decimal.
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            // Thiết lập mối quan hệ 1-nhiều
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId);
        }
    }
}