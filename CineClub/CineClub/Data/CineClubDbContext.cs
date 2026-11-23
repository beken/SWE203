using Microsoft.EntityFrameworkCore;
using CineClub.Models;
public class CineClubDbContext : DbContext
{
    public CineClubDbContext(DbContextOptions<CineClubDbContext> options) : base(options)
    {
    }

    public DbSet<Movie> Movies { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<Review> Reviews { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Movie: index on Title
        modelBuilder.Entity<Movie>().HasIndex(m => m.Title);

        // Genre: unique Name
        modelBuilder.Entity<Genre>().HasIndex(g => g.Name).IsUnique();

        // Movie <-> Genre: many-to-many, join table "MovieGenre"
        modelBuilder.Entity<Movie>()
            .HasMany(m => m.Genres)
            .WithMany(g => g.Movies)
            .UsingEntity<Dictionary<string, object>>(
                "MovieGenre",
                j => j.HasOne<Genre>().WithMany().HasForeignKey("GenreId"),
                j => j.HasOne<Movie>().WithMany().HasForeignKey("MovieId"),
                j => j.HasKey("MovieId", "GenreId"));

        // Movie -> Review: one-to-many
        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasOne(r => r.Movie)
                  .WithMany(m => m.Reviews)
                  .HasForeignKey(r => r.MovieId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(r => new { r.MovieId, r.UserId }).IsUnique();

            entity.ToTable(t => t.HasCheckConstraint("CK_Review_Rating", "Rating BETWEEN 1 AND 5"));
        });
    }
}