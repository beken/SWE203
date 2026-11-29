using System.ComponentModel.DataAnnotations;

namespace CineClub.Dtos;

public class CreateReviewDto        // what the client sends
{
    [Range(1, 5)]
    public int Rating { get; set; }

    [MaxLength(1000)]
    public string? Comment { get; set; }
}