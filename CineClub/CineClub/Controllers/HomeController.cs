using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CineClub.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;

namespace CineClub.Controllers;

public class HomeController : Controller
{
    private readonly CineClubDbContext _context;

    public HomeController(CineClubDbContext context)
    {
        _context = context;
    }
    public IActionResult Index()
    {
        var movies = _context.Movies
            .Include(m => m.Genres)
            .Include(m => m.Reviews)                 // for the average rating
            .OrderByDescending(m => m.ReleaseYear)
            .Take(6).ToList();
        return View(movies);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    // 500: UseExceptionHandler("/Home/Error") re-runs the request here after an unhandled exception.
    // The exception itself is already written to the log; the user only sees a friendly page and a Request ID.
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    // 404 and other error codes: UseStatusCodePagesWithReExecute("/Home/Status/{0}") re-runs the request here.
    // The original status code (for example 404) is kept in the response.
    [Route("Home/Status/{code:int}")]
    public IActionResult Status(int code)
    {
        // the path the user actually asked for, before the re-execute
        var feature = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
        ViewData["OriginalPath"] = feature?.OriginalPath;
        return View(code);
    }

    // Demo only: throws an exception so we can see the 500 page (Production) or the developer page (Development)
    [Authorize(Roles = "Admin")]
    public IActionResult Crash()
    {
        throw new InvalidOperationException("Test exception from /Home/Crash");
    }
}
