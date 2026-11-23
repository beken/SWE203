namespace CineClub.Dtos;

public class MovieDto            // what the API returns
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int ReleaseYear { get; set; }
    public List<string> GenreNames { get; set; } = new();
    public double? AverageRating { get; set; }
}