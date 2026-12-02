namespace ProductReview.Models;

// View model for one row of the product list page (Views/Products/Index.cshtml).
// A view model carries only the data a view needs, instead of the whole entity.
public class ProductListItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }

    // null when the product has no reviews (the page shows "-").
    public double? AverageRating { get; set; }

    public int ReviewCount { get; set; }
}
