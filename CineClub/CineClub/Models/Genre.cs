using System.ComponentModel.DataAnnotations;

namespace CineClub.Models;

public class Genre
{
    public int Id { get; set; }                               // PK

    [Required, MaxLength(50)]
    public string Name { get; set; } = "";

    public List<Movie> Movies { get; set; } = new();          // many-to-many
}


