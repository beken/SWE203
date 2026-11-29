namespace CineClub.Dtos;

public class ReviewDto              // what the API returns
{
    public int Id { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime ReviewDate { get; set; }
    public string UserName { get; set; } = "";
}