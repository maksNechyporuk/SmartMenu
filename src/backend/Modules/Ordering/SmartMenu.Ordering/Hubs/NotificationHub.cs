using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace SmartMenu.Ordering.Hubs;

[Authorize]
public class NotificationHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var venueId = Context.User?.Claims.FirstOrDefault(c => c.Type == "venueId")?.Value;
        if (!string.IsNullOrEmpty(venueId))
            await Groups.AddToGroupAsync(Context.ConnectionId, venueId);

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var venueId = Context.User?.Claims.FirstOrDefault(c => c.Type == "venueId")?.Value;
        if (!string.IsNullOrEmpty(venueId))
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, venueId);

        await base.OnDisconnectedAsync(exception);
    }
}
