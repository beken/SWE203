namespace ProductReview.Models;

// A review written by a visitor for one product.
// EF Core maps this class to the "Reviews" table (see Data/AppDbContext.cs).
public class Review
{
    // Primary key. The database generates it when a new review is saved.
    public int Id { get; set; }

    // Foreign key to Product. Each review belongs to exactly one product.
    public int ProductId { get; set; }

    // Navigation property back to the product (may be null if not loaded).
    public Product? Product { get; set; }

    // Name typed by the visitor (no login in this application). Max 50 characters.
    public string VisitorName { get; set; } = string.Empty;

    // Valid values: 1 to 5. The database does not check this; your API must.
    public int Rating { get; set; }

    // The review text. Max 500 characters.
    public string Text { get; set; } = string.Empty;

    // When the review was written. Set it on the server when a review is created.
    public DateTime CreatedAt { get; set; }
}
