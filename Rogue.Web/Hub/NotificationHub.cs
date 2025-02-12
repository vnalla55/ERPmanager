using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
namespace Rogue.Web
{
    public class NotificationHub : Hub
    {
        public static readonly ConcurrentDictionary<string, string> UserConnections = new ConcurrentDictionary<string, string>();
        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
        public override async Task OnConnectedAsync()
        {
            var currentId = (Context.User?.Identity as ClaimsIdentity);
            if (currentId.Claims != null && currentId.Claims.Count() > 0)
            {
               var userId = currentId.Claims.ElementAt(0).Value;
                if (!string.IsNullOrEmpty(userId))
                {
                    UserConnections[userId] = Context.ConnectionId; 
                }
            }
            await base.OnConnectedAsync();
        }

        // Called when a client disconnects
        public override async Task OnDisconnectedAsync(Exception exception)
        {
            var currentId = (Context.User?.Identity as ClaimsIdentity);
            if (currentId.Claims != null && currentId.Claims.Count() > 0)
            {
                var userId = currentId.Claims.ElementAt(0).Value;
                if (!string.IsNullOrEmpty(userId))
                {
                    UserConnections.TryRemove(userId, out _);
                }
            }
            await base.OnDisconnectedAsync(exception);
        }

        // Send a notification to a specific user
        public async Task SendNotificationToUser(string userId, string message)
        {
            if (UserConnections.TryGetValue(userId, out var connectionId))
            {
                await Clients.Client(connectionId).SendAsync("ReceiveNotification", message);
            }
        }
    }
}
