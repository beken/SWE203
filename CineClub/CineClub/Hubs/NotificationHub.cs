using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace CineClub.Hubs;

[Authorize]                        // only logged-in users get notifications
public class NotificationHub : Hub
{
    // no methods: the browser only listens, the server sends with IHubContext
}