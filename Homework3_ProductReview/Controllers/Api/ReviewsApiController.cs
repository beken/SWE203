using Microsoft.AspNetCore.Mvc;
using ProductReview.Data;

namespace ProductReview.Controllers.Api;

[ApiController]
[Route("api/reviews")]
public class ReviewsApiController : ControllerBase
{
    private readonly AppDbContext _db;

    public ReviewsApiController(AppDbContext db)
    {
        _db = db;
    }

    // TODO (Feature 1): POST /api/reviews
    //   Request body (JSON), as sent by the form on the product detail page:
    //     { "productId": 1, "visitorName": "Ayse", "rating": 5, "text": "Great!" }
    //   - 400 Bad Request: missing or invalid input
    //       (empty name or text, rating not between 1 and 5, ...)
    //   - 404 Not Found: the product does not exist
    //   - 201 Created: the review is saved (set CreatedAt on the server)

    // TODO (Feature 2): PUT /api/reviews/{id}
    //   Request body (JSON): { "rating": 4, "text": "Updated text" }
    //   Only the rating and the text can be changed.
    //   - 400 Bad Request: invalid input
    //   - 404 Not Found: the review does not exist
    //   - 200 OK: the review is updated

    // TODO (Feature 4): GET /api/reviews/product/{productId}
    //   Return all reviews of the product as a JSON array.
    //   Each item: visitor name, rating, review text, review date.
    //   - 404 Not Found: the product does not exist
    //   - 200 OK: the list (an empty array if the product has no reviews)
}
