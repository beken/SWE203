using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace CineClub.Hubs;

[Authorize]                                  // only logged-in users can connect
public class LiveBoardHub : Hub
{
    // called by the browser: connection.invoke("SendMessage", text)
    public async Task SendMessage(string message)
    {
        var user = Context.User?.Identity?.Name ?? "unknown";
        await Clients.All.SendAsync("ReceiveMessage", user, message, DateTime.Now.ToString("HH:mm"));
    }
}