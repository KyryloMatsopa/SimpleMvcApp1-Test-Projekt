using Microsoft.EntityFrameworkCore;

namespace SimpleMvcApp.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }

        // Перевизначення OnModelCreating для вказівки точного типу для Price
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)"); // Вказуємо точність і масштаб для ціни
        }
    }
}
