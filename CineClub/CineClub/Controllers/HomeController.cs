using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CineClub.Models;
using Microsoft.EntityFrameworkCore;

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

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
