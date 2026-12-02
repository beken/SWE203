using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ProductReview.Models;

namespace ProductReview.Controllers;

// Only used for the root URL and the error page.
public class HomeController : Controller
{
    // GET /Home -> redirects to the product list.
    public IActionResult Index() => RedirectToAction("Index", "Products");

    // Error page used by UseExceptionHandler("/Home/Error") in Program.cs.
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
