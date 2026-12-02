using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductReview.Data;
using ProductReview.Models;

namespace ProductReview.Controllers;

public class ProductsController : Controller
{
    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db)
    {
        _db = db;
    }

    // GET /Products  (also the home page)
    // Reads the products from the database and renders Views/Products/Index.cshtml.
    public async Task<IActionResult> Index()
    {
        var products = await _db.Products
            .OrderBy(p => p.Name)
            // Select runs in the database: only the needed columns and the
            // review count/average are calculated by SQL.
            .Select(p => new ProductListItemViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Category = p.Category,
                Price = p.Price,
                ReviewCount = p.Reviews.Count,
                // A product without reviews has no average, so we use null.
                // The cast to double avoids integer division.
                AverageRating = p.Reviews.Any() ? p.Reviews.Average(r => (double)r.Rating) : null
            })
            .ToListAsync();

        return View(products);
    }

    // GET /Products/Details/5
    // Loads one product with its reviews (newest first) and renders
    // Views/Products/Details.cshtml. That page also contains the review form,
    // which sends the new review to POST /api/reviews (Feature 1).
    public async Task<IActionResult> Details(int id)
    {
        var product = await _db.Products
            // Include loads the related reviews in the same query (eager loading).
            .Include(p => p.Reviews.OrderByDescending(r => r.CreatedAt))
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }
}
