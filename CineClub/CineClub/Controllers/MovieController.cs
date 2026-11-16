using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CineClub.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace CineClub.Controllers;

public class MovieController : Controller
{
    private readonly CineClubDbContext _context;

    public MovieController(CineClubDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return RedirectToAction("List");
    }

    public IActionResult List(string searchString, int? genreId, string? sortOrder, int page = 1)
    {   
        IQueryable<Movie> query = _context.Movies.Include(m => m.Genre);

        // filter by title & genre
        if (!string.IsNullOrEmpty(searchString))                         
            query = query.Where(m => m.Title.Contains(searchString));
        if (genreId.HasValue)
            query = query.Where(m => m.GenreId == genreId.Value);

         // sorting
        query = sortOrder switch
        {
            "title_desc" => query.OrderByDescending(m => m.Title),
            "year"       => query.OrderBy(m => m.ReleaseYear),
            "year_desc"  => query.OrderByDescending(m => m.ReleaseYear),
            "genre"      => query.OrderBy(m => m.Genre.Name).ThenBy(m => m.Title),
            "genre_desc" => query.OrderByDescending(m => m.Genre.Name).ThenBy(m => m.Title),
            _            => query.OrderBy(m => m.Title)      // default: title ascending
        };

        // paging
        int pageSize = 5;
        int totalCount = query.Count();         // total filtered movies
        int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        query = query
            .Skip((page - 1) * pageSize)   // skip previous pages
            .Take(pageSize);             // take one page
            
        ViewData["Page"] = page;
        ViewData["TotalPages"] = totalPages;
        ViewData["TitleSort"] = string.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
        ViewData["YearSort"]  = sortOrder == "year"  ? "year_desc"  : "year";
        ViewData["GenreSort"] = sortOrder == "genre" ? "genre_desc" : "genre";
        ViewData["CurrentFilter"] = searchString;
        ViewData["CurrentGenreId"] = genreId;
        ViewBag.Genres = new SelectList(_context.Genres.ToList(), "Id", "Name");
        return View(query.ToList());
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        ViewBag.Genres = 
        new SelectList(
            _context.Genres.ToList(), 
            "Id", "Name");

        return View();
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Create(Movie movie)
    {   
        ViewBag.Genres = 
        new SelectList(
            _context.Genres.ToList(), 
            "Id", "Name");

        _context.Movies.Add(movie);  
        _context.SaveChanges(); 
        return RedirectToAction("List");
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Edit(int id)
    {
        var movie = _context.Movies.Find(id);
        if (movie == null)
        {
            return NotFound();
        }
        ViewBag.GenreId = new SelectList(
            _context.Genres.ToList(), 
            "Id", "Name", movie.GenreId);

        return View(movie);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Edit(Movie movie)
    {
        var existingMovie = _context.Movies.Find(movie.Id);
        if (existingMovie == null)
        {
            return NotFound();
        }
        existingMovie.Title = movie.Title;
        existingMovie.ReleaseYear = movie.ReleaseYear;
        existingMovie.GenreId = movie.GenreId;

        //_context.Movies.Update(movie);
        _context.SaveChanges();
        return RedirectToAction("List");
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(int id)
    {
        var movie = _context.Movies.Find(id);
        if (movie == null)
        {
            return NotFound();
        }
        _context.Entry(movie)
                .Reference(m => m.Genre)
                .Load();

        return View(movie);
    }
    [HttpPost]
    [ActionName("Delete")]
    [Authorize(Roles = "Admin")]
    public IActionResult DeleteConfirmed(int id)
    { 
        var movie = _context.Movies.Find(id);
        _context.Movies.Remove(movie);
        _context.SaveChanges();
        return RedirectToAction("List");
    }

}
