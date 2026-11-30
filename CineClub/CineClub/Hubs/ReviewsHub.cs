using Microsoft.AspNetCore.SignalR;
using CineClub.Services;

namespace CineClub.Hubs;

public class ReviewsHub : Hub              // no [Authorize]: visitors can watch reviews too
{
    private readonly ViewerCounter _counter;

    public ReviewsHub(ViewerCounter counter) => _counter = counter;   // Singleton, injected

    // the Details page connects with /reviewsHub?movieId=5
    private string MovieId =>
        Context.GetHttpContext()?.Request.Query["movieId"].ToString() ?? "";

    public override async Task OnConnectedAsync()          // page opened
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"movie-{MovieId}");

        int count = _counter.Increment(MovieId);
        await Clients.Group($"movie-{MovieId}").SendAsync("ViewerCount", count);

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)   // tab closed / page left
    {
        int count = _counter.Decrement(MovieId);
        await Clients.Group($"movie-{MovieId}").SendAsync("ViewerCount", count);

        await base.OnDisconnectedAsync(exception);
    }
}