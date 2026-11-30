using Microsoft.AspNetCore.SignalR;

namespace CineClub.Hubs;

public class ReviewsHub : Hub              // no [Authorize]: visitors can watch reviews too
{
    public override async Task OnConnectedAsync()
    {
        // the Details page connects with /reviewsHub?movieId=5
        var movieId = Context.GetHttpContext()?.Request.Query["movieId"];
        await Groups.AddToGroupAsync(Context.ConnectionId, $"movie-{movieId}");
        await base.OnConnectedAsync();
    }
}