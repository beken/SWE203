using Microsoft.EntityFrameworkCore;
using ProductReview.Models;

namespace ProductReview.Data;

// The EF Core database context: the bridge between the C# classes and the
// SQLite database. Each DbSet is a table you can query with LINQ.
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Review> Reviews => Set<Review>();

    // Fluent API configuration: column rules and the relationship.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(e =>
        {
            e.Property(p => p.Name).IsRequired().HasMaxLength(100);
            e.Property(p => p.Category).HasMaxLength(50);
            e.Property(p => p.Description).HasMaxLength(500);

            // SQLite cannot sort or compare decimal columns in queries.
            // Storing Price as a double (REAL) makes OrderBy(p => p.Price) work.
            e.Property(p => p.Price).HasConversion<double>();
        });

        modelBuilder.Entity<Review>(e =>
        {
            e.Property(r => r.VisitorName).IsRequired().HasMaxLength(50);
            e.Property(r => r.Text).IsRequired().HasMaxLength(500);

            // One product - many reviews. Deleting a product deletes its reviews.
            e.HasOne(r => r.Product)
             .WithMany(p => p.Reviews)
             .HasForeignKey(r => r.ProductId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // Sample products and reviews (Data/SeedData.cs).
        SeedData.Seed(modelBuilder);
    }
}
