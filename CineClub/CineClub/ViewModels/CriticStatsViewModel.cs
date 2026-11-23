namespace CineClub.ViewModels;

public class CriticStatsViewModel
{
    public int ReviewCount { get; set; }
    public double MyAverage { get; set; }
    public double OverallAverage { get; set; }
    public List<GenreStat> Genres { get; set; } = new();
}

public class GenreStat
{
    public string Genre { get; set; } = "";
    public int Count { get; set; }
    public double Average { get; set; }
}