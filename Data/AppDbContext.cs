using Microsoft.EntityFrameworkCore;
using OrderingSystemApi.Models;

namespace OrderingSystemApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
        .Property(product => product.IsActive)
        .HasDefaultValue(true);
        
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(item => new {item.OrderId, item.ProductId});

            entity.HasOne(item => item.Order)
            .WithMany(order => order.Items)
            .HasForeignKey(item => item.OrderId);

            entity.HasOne(item => item.Product)
            .WithMany()
            .HasForeignKey(item => item.ProductId);
            
            entity.HasOne(item => item.Product)
            .WithMany()
            .HasForeignKey(item => item.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
        });
    }
}