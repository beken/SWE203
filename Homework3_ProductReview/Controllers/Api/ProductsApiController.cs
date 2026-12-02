using Microsoft.AspNetCore.Mvc;
using ProductReview.Data;

namespace ProductReview.Controllers.Api;

[ApiController]
[Route("api/products")]
public class ProductsApiController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductsApiController(AppDbContext db)
    {
        _db = db;
    }

    // TODO (Feature 3): GET /api/products/top-rated
    //   Return the five products with the highest average rating as a JSON array.
    //   Each item: product name, average rating, number of reviews.
    //   Products without reviews are not included.
    //   Hint: ProductsController.Index already calculates the average rating
    //   and the review count of each product with LINQ.

    // TODO (Feature 5): GET /api/products
    //   Optional query string parameters, for example:
    //     /api/products?category=Electronics&minRating=3&sortBy=price&order=desc
    //   - category: only products in this category
    //   - minRating (1-5): only products whose average rating is at least this
    //     value (products without reviews are not included)
    //   - sortBy: name, price or rating;  order: asc or desc (default asc)
    //   Each item: id, name, category, price, average rating (null if no reviews)
    //   and number of reviews.
    //   - No parameters: all products sorted by name.
    //   - 400 Bad Request: minRating outside 1-5, or unknown sortBy/order value.
    //   Hint: values in the query string (?category=Electronics) are bound to
    //   action parameters with the same name, like route values. Use nullable
    //   types (string?, int?) so that a missing parameter arrives as null.
    //   Build the query step by step: start with _db.Products and add a .Where()
    //   only for the parameters that were given.
}
