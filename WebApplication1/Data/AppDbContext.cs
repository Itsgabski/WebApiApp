using Microsoft.EntityFrameworkCore;
using WebApplication1.Domain;

namespace WebApplication1.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .Property(x => x.Price)
            .HasMaxLength(50)
            .IsRequired();
        modelBuilder.Entity<Product>()
            .Property(x => x.Stock)
            .HasDefaultValue(0)
            .IsRequired();
        modelBuilder.Entity<Product>()
            .Property(x => x.Name)
            .HasPrecision(18, 2)
            .IsRequired();
        modelBuilder.Entity<Product>()
            .HasOne(x => x.Supplier)
            .WithMany(a => a.Products)
            .HasForeignKey(x => x.SupplierId);

        base.OnModelCreating(modelBuilder);
    }
}
