namespace CineClub.ViewModels;

public class UserListViewModel
{
    public string Id { get; set; } = "";
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public IList<string> Roles { get; set; } = new List<string>();
    public int ReviewCount { get; set; }
}