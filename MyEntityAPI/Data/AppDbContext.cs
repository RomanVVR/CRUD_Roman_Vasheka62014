
using Microsoft.EntityFrameworkCore;
using MyEntityAPI.Models;

namespace MyEntityAPI.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Produkt> Produkty { get; set; } = null!;

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Produkt>(eb =>
            {
                eb.Property(p => p.Nazwa).IsRequired();
                eb.Property(p => p.Kategoria).IsRequired();
                eb.Property(p => p.Cena).HasColumnType("decimal(18,2)");
            });
        }
    }
}
