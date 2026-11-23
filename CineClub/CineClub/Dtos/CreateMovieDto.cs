using System.ComponentModel.DataAnnotations;

namespace CineClub.Dtos;

public class CreateMovieDto            // what the client sends
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = "";

    [Range(1888, 2100)]
    public int ReleaseYear { get; set; }

    public string? Description { get; set; }

    public List<int> GenreIds { get; set; } = new();
}