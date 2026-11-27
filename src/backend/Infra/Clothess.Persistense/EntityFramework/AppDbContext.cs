using System.Reflection;
using Clothess.Core.Clothes;
using Clothess.Core.Orders;
using Microsoft.EntityFrameworkCore;

namespace Clothess.Persistense.EntityFramework;

public sealed class AppDbContext : DbContext
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ClothesImage> ClothesImages => Set<ClothesImage>();
    public DbSet<Order> Orders => Set<Order>();

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("clothess");
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}
