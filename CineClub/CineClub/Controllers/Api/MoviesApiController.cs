using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CineClub.Dtos;
using CineClub.Models;
using Microsoft.AspNetCore.Authorization;

namespace CineClub.Controllers.Api;

[ApiController]
[Route("api/movies")]
[Authorize(Policy = "AdminOnly")]
public class MoviesApiController : ControllerBase
{
    private readonly CineClubDbContext _context;

    public MoviesApiController(CineClubDbContext context)
    {
        _context = context;
    }

    // GET: /api/movies 
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
    {
        /*
        var movies = await _context.Movies
            .Include(m => m.Genres)
            .ToListAsync();
        */

        var movies = await _context.Movies
            .OrderBy(m => m.Title)
            .Select(m => new MovieDto
            {
                Id = m.Id,
                Title = m.Title,
                ReleaseYear = m.ReleaseYear,
                GenreNames = m.Genres.Select(g => g.Name).ToList(),
                AverageRating = m.Reviews.Average(r => (double?)r.Rating)
            })
            .ToListAsync();

        return Ok(movies);
    }

    // GET: /api/movies/export   -> downloads movies.csv
    [HttpGet("export")]
    [AllowAnonymous]
    public async Task<IActionResult> Export()
    {
        var movies = await _context.Movies
            .Include(m => m.Genres)
            .OrderBy(m => m.Title)
            .ToListAsync();

        var csv = new System.Text.StringBuilder();
        csv.AppendLine("Id,Title,ReleaseYear,Genres");
        foreach (var m in movies)
        {
            var genres = string.Join(" | ", m.Genres.Select(g => g.Name));
            csv.AppendLine($"{m.Id},\"{m.Title}\",{m.ReleaseYear},{genres}");
        }

        var bytes = System.Text.Encoding.UTF8.GetBytes(csv.ToString());
        return File(bytes, "text/csv", "movies.csv");
    }

    // GET: /api/movies/5
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var movie = await _context.Movies
            .Where(m => m.Id == id)
            .Select(m => new MovieDto
            {
                Id = m.Id,
                Title = m.Title,
                ReleaseYear = m.ReleaseYear,
                GenreNames = m.Genres.Select(g => g.Name).ToList(),
                AverageRating = m.Reviews.Average(r => (double?)r.Rating)
            })
            .FirstOrDefaultAsync();

        if (movie == null) return NotFound();      // 404
        return Ok(movie);                          // 200
    }

    // GET: /api/movies/search?q=inc
    [HttpGet("search")]
    [AllowAnonymous]
    public async Task<IActionResult> Search(string? q)
    {
        if (string.IsNullOrWhiteSpace(q)) return BadRequest("q is required.");   // 400

        var movies = await _context.Movies
            .Where(m => EF.Functions.Like(m.Title, $"%{q}%"))
            .OrderBy(m => m.Title)
            .Select(m => new MovieDto
            {
                Id = m.Id,
                Title = m.Title,
                ReleaseYear = m.ReleaseYear,
                GenreNames = m.Genres.Select(g => g.Name).ToList(),
                AverageRating = m.Reviews.Average(r => (double?)r.Rating)
            })
            .ToListAsync();

        return Ok(movies);
    }

    // POST: /api/movies
    [HttpPost]
    public async Task<IActionResult> Create(CreateMovieDto dto)
    {
        var movie = new Movie
        {
            Title = dto.Title,
            ReleaseYear = dto.ReleaseYear,
            Description = dto.Description,
            Genres = await _context.Genres.Where(g => dto.GenreIds.Contains(g.Id)).ToListAsync()
        };

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();

        var result = new MovieDto
        {
            Id = movie.Id,
            Title = movie.Title,
            ReleaseYear = movie.ReleaseYear,
            GenreNames = movie.Genres.Select(g => g.Name).ToList(),
            AverageRating = null
        };

        // 201 Created + Location: /api/movies/{id}
        return CreatedAtAction(nameof(GetById), new { id = movie.Id }, result);
    }

    // PUT: /api/movies/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CreateMovieDto dto)
    {
        var movie = await _context.Movies
            .Include(m => m.Genres)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null) return NotFound();                 // 404

        movie.Title = dto.Title;
        movie.ReleaseYear = dto.ReleaseYear;
        movie.Description = dto.Description;

        movie.Genres.Clear();                                 // replace the genres
        movie.Genres.AddRange(await _context.Genres
            .Where(g => dto.GenreIds.Contains(g.Id)).ToListAsync());

        await _context.SaveChangesAsync();
        return NoContent();                                   // 204
    }

    // DELETE: /api/movies/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null) return NotFound();                 // 404

        _context.Movies.Remove(movie);                        // reviews and MovieGenre rows are deleted by cascade
        await _context.SaveChangesAsync();
        return NoContent();                                   // 204
    }
}