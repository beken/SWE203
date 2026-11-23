using System.Text.Json;
using CineClub.Models;
using Microsoft.AspNetCore.Identity;

namespace CineClub.Data;

public static class SeedCineClubData
{
    // shapes of the JSON file
    private record SeedFile(List<string> Genres, List<SeedMovie> Movies, List<SeedReview> Reviews);
    private record SeedMovie(string Title, int ReleaseYear, string? Description, List<string> Genres);
    private record SeedReview(string Movie, string User, int Rating, string? Comment, int DaysAgo);

    public static void EnsurePopulated(IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<CineClubDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var env = scope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();

        if (context.Movies.Any())
            return;   // already seeded

        var path = Path.Combine(env.ContentRootPath, "Data", "SeedData", "movies.json");
        var data = JsonSerializer.Deserialize<SeedFile>(File.ReadAllText(path),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;

        // genres
        var genres = data.Genres.ToDictionary(n => n, n => new Genre { Name = n });
        context.Genres.AddRange(genres.Values);

        // movies (many-to-many with genres)
        var movies = data.Movies.ToDictionary(m => m.Title, m => new Movie
        {
            Title = m.Title,
            ReleaseYear = m.ReleaseYear,
            Description = m.Description,
            Genres = m.Genres.Select(g => genres[g]).ToList()
        });
        context.Movies.AddRange(movies.Values);

        // reviews (linked to Identity users by user name)
        foreach (var r in data.Reviews)
        {
            var user = userManager.FindByNameAsync(r.User).Result;
            context.Reviews.Add(new Review
            {
                Movie = movies[r.Movie],
                UserId = user?.Id,
                Rating = r.Rating,
                Comment = r.Comment,
                ReviewDate = DateTime.UtcNow.AddDays(-r.DaysAgo)
            });
        }

        context.SaveChanges();
    }
}