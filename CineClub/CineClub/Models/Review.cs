using System.ComponentModel.DataAnnotations;

namespace CineClub.Models;

public class Review
{
    public int Id { get; set; }                  // PK

    public int MovieId { get; set; }             // FK
    public Movie? Movie { get; set; }            // navigation property

    public string? UserId { get; set; }          // logical reference to AspNetUsers.Id (Identity DB, no FK)

    [Range(1, 5)]
    public int Rating { get; set; }

    [MaxLength(1000)]
    public string? Comment { get; set; }

    public DateTime ReviewDate { get; set; }
    public DateTime? UpdatedDate { get; set; }   // set when the review is edited
}

