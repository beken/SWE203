using Microsoft.EntityFrameworkCore;
using CineClub.Models;
public class CineClubDbContext : DbContext
{
    public CineClubDbContext(DbContextOptions<CineClubDbContext> options) : base(options)
    {
    }

    public DbSet<Movie> Movies { get; set; }
    public DbSet<Genre> Genres { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Movie>()
            .HasOne(m => m.Genre)
            .WithMany(g => g.Movies)
            .HasForeignKey(m => m.GenreId)
            .OnDelete(DeleteBehavior.SetNull); 

        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Comedy" },
            new Genre { Id = 2, Name = "Drama" },
            new Genre { Id = 3, Name = "Action" },
            new Genre { Id = 4, Name = "Sci-Fi" }
        );

        modelBuilder.Entity<Movie>().HasData(
        new Movie { Id = 1, Title = "The Shawshank Redemption", ReleaseYear = 1994, GenreId = 2 },
        new Movie { Id = 2, Title = "The Godfather", ReleaseYear = 1972, GenreId = 2 },
        new Movie { Id = 3, Title = "The Dark Knight", ReleaseYear = 2008, GenreId = 3 },
        new Movie { Id = 4, Title = "Forrest Gump", ReleaseYear = 1994, GenreId = 2 },
        new Movie { Id = 5, Title = "Fight Club", ReleaseYear = 1999, GenreId = 2 },
        new Movie { Id = 6, Title = "Parasite", ReleaseYear = 2019, GenreId = 2 },
        new Movie { Id = 7, Title = "The Grand Budapest Hotel", ReleaseYear = 2014, GenreId = 1 },
        new Movie { Id = 8, Title = "Superbad", ReleaseYear = 2007, GenreId = 1 },
        new Movie { Id = 9, Title = "The Intouchables", ReleaseYear = 2011, GenreId = 1 },
        new Movie { Id = 10, Title = "Groundhog Day", ReleaseYear = 1993, GenreId = 1 },
        new Movie { Id = 11, Title = "Gladiator", ReleaseYear = 2000, GenreId = 3 },
        new Movie { Id = 12, Title = "Mad Max: Fury Road", ReleaseYear = 2015, GenreId = 3 },
        new Movie { Id = 13, Title = "John Wick", ReleaseYear = 2014, GenreId = 3 },
        new Movie { Id = 14, Title = "Inception", ReleaseYear = 2010, GenreId = 4 },
        new Movie { Id = 15, Title = "Interstellar", ReleaseYear = 2014, GenreId = 4 },
        new Movie { Id = 16, Title = "The Matrix", ReleaseYear = 1999, GenreId = 4 },
        new Movie { Id = 17, Title = "Blade Runner 2049", ReleaseYear = 2017, GenreId = 4 },
        new Movie { Id = 18, Title = "Arrival", ReleaseYear = 2016, GenreId = 4 }
        );

    }
}