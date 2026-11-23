using System.ComponentModel.DataAnnotations;

namespace CineClub.Models;

public class Movie
{
    public int Id { get; set; }                               // PK

    [Required, MaxLength(200)]
    public string Title { get; set; } = "";

    public string? Description { get; set; }                  // nullable

    public int ReleaseYear { get; set; }

    public List<Genre> Genres { get; set; } = new();          // many-to-many
    public List<Review> Reviews { get; set; } = new();        // one-to-many
}


