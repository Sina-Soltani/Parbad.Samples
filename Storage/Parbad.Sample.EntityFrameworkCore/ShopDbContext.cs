using Microsoft.EntityFrameworkCore;

namespace Parbad.Sample.EntityFrameworkCore;

/// <summary>
/// The application's own DbContext. Parbad's tables (payment and transaction, in the schema "parbad") are part of it,
/// so they live in the application's database and are created by the application's migrations.
/// </summary>
public class ShopDbContext : DbContext
{
    public ShopDbContext(DbContextOptions<ShopDbContext> options) : base(options)
    {
    }

    // The application's own entities go here, e.g.:
    // public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Adds Parbad's entities. To change the table names or the schema:
        // modelBuilder.UseParbad(options => options.DefaultSchema = "shop");
        modelBuilder.UseParbad();
    }
}
