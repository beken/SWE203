namespace ProductReview.Models;

// A product that visitors can review.
// EF Core maps this class to the "Products" table (see Data/AppDbContext.cs).
public class Product
{
    // Primary key. EF Core recognises a property named "Id" automatically.
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }

    // Navigation property: one product has many reviews (one-to-many).
    // Use it in LINQ queries, e.g. p.Reviews.Count or p.Reviews.Average(...).
    public List<Review> Reviews { get; set; } = new();
}
