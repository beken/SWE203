using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CineClub.Models;
using Microsoft.AspNetCore.SignalR;
using CineClub.Hubs;
using CineClub.Helpers;

namespace CineClub.Controllers;

public class MovieController : Controller
{
    private readonly CineClubDbContext _context;
    private readonly IHubContext<NotificationHub> _notifications;

    public MovieController(CineClubDbContext context, IHubContext<NotificationHub> notifications)
    {
        _context = context;
        _notifications = notifications;
    }

    public IActionResult Index()
    {
        return RedirectToAction("List");
    }

    public async Task<IActionResult> List(string? searchString, int[] genreIds, string? sortOrder, int page = 1)
    {
        IQueryable<Movie> query = _context.Movies.Include(m => m.Genres);

        // filtering
        if (!string.IsNullOrEmpty(searchString))
            query = query.Where(m => EF.Functions.Like(m.Title, $"%{searchString}%"));

        // one of the movie's genres is in the selected list
        if (genreIds.Length > 0)
            query = query.Where(m => m.Genres.Any(g => genreIds.Contains(g.Id)));

        // sorting (no genre sort: a movie can have several genres)
        query = sortOrder switch
        {
            "title_desc" => query.OrderByDescending(m => m.Title),
            "year"       => query.OrderBy(m => m.ReleaseYear),
            "year_desc"  => query.OrderByDescending(m => m.ReleaseYear),
            _            => query.OrderBy(m => m.Title)
        };

        // paging
        int pageSize = 5;
        int totalCount = await query.CountAsync();
        int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        query = query.Skip((page - 1) * pageSize).Take(pageSize);

        ViewData["Page"] = page;
        ViewData["TotalPages"] = totalPages;
        ViewData["TitleSort"] = string.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
        ViewData["YearSort"] = sortOrder == "year" ? "year_desc" : "year";
        ViewData["CurrentSearch"] = searchString;
        ViewData["CurrentGenres"] = genreIds;
        ViewData["CurrentSort"] = sortOrder;
        ViewBag.Genres = new MultiSelectList(await _context.Genres.OrderBy(g => g.Name).ToListAsync(), "Id", "Name", genreIds);

        //return View(await query.ToListAsync());

        var movies = await query.ToListAsync();

        // AJAX request -> only the table, not the whole page
        if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            return PartialView("_MovieTable", movies);

        return View(movies);
    }
    // Attribute route: /movies/5/the-matrix
    // {id:int} is a route constraint: /movies/abc does not match this route at all
    // {slug?} is optional and only makes the URL readable; the id finds the movie
    [HttpGet("movies/{id:int}/{slug?}")]
    public async Task<IActionResult> Details(int id, string? slug)
    {
        var movie = await _context.Movies
            .Include(m => m.Genres)
            .Include(m => m.Reviews)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null) return NotFound();

        // one canonical URL per movie: a missing or wrong slug redirects to the correct one (301)
        var expectedSlug = SlugHelper.ToSlug(movie.Title, movie.ReleaseYear);
        if (slug != expectedSlug)
            return RedirectToActionPermanent(nameof(Details), new { id, slug = expectedSlug });

        return View(movie);
    }

    [HttpGet]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Genres = new MultiSelectList(await _context.Genres.ToListAsync(), "Id", "Name");
        return View();
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create(Movie movie, int[] genreIds)
    {
        movie.Genres = await _context.Genres.Where(g => genreIds.Contains(g.Id)).ToListAsync();

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();

        // notify all logged-in users
        await _notifications.Clients.All.SendAsync("Notify",
                                                    $"New movie: {movie.Title}",
                                                    Url.Action("Details", "Movie", new { id = movie.Id, slug = SlugHelper.ToSlug(movie.Title, movie.ReleaseYear) }));

        return RedirectToAction("List");
    }

    [HttpGet]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Edit(int id)
    {
        var movie = await _context.Movies.Include(m => m.Genres).FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null)
            return NotFound();

        ViewBag.Genres = new MultiSelectList(await _context.Genres.ToListAsync(), "Id", "Name",
                                             movie.Genres.Select(g => g.Id));   // selected genres
        return View(movie);
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Edit(Movie movie, int[] genreIds)
    {
        var existingMovie = await _context.Movies.Include(m => m.Genres).FirstOrDefaultAsync(m => m.Id == movie.Id);
        if (existingMovie == null)
            return NotFound();

        existingMovie.Title = movie.Title;
        existingMovie.Description = movie.Description;
        existingMovie.ReleaseYear = movie.ReleaseYear;

        existingMovie.Genres.Clear();                    // EF deletes old MovieGenre rows
        existingMovie.Genres.AddRange(await _context.Genres
            .Where(g => genreIds.Contains(g.Id)).ToListAsync());   // EF inserts new rows

        await _context.SaveChangesAsync();
        return RedirectToAction("List");
    }

    [HttpGet]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null)
            return NotFound();

        await _context.Entry(movie).Collection(m => m.Genres).LoadAsync();   // explicit loading
        return View(movie);
    }

    [HttpPost]
    [ActionName("Delete")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null)
            return NotFound();

        _context.Movies.Remove(movie);   // MovieGenre rows and reviews are deleted (cascade)
        await _context.SaveChangesAsync();
        return RedirectToAction("List");
    }
}