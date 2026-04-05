using AMS.Model.Dto.SignalR;
using AMS.Service.Repository.SignalR;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace AMS.API.SignalR
{
    public class UserPresenceHub(UserPresenceService presenceService) : Hub
    {
        private readonly UserPresenceService _presenceService = presenceService;

        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value
                        ?? Context.User?.Identity?.Name
                        ?? userId;

            if (!string.IsNullOrWhiteSpace(userId))
            {
                _presenceService.RegisterConnection(userId, userName ?? userId, Context.ConnectionId);
                await BroadcastUserList();
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!string.IsNullOrWhiteSpace(userId))
            {
                _presenceService.RemoveConnection(userId, Context.ConnectionId);
                await BroadcastUserList();
            }

            await base.OnDisconnectedAsync(exception);
        }

        /// <summary>Called by the client on any user interaction to keep the session alive.</summary>
        public Task UserActivity()
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!string.IsNullOrWhiteSpace(userId))
                _presenceService.UpdateActivity(userId);

            return Task.CompletedTask;
        }

        /// <summary>Called when the user explicitly signs out to remove all their connections immediately.</summary>
        public async Task UserLoggedOut()
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!string.IsNullOrWhiteSpace(userId))
            {
                _presenceService.RemoveUser(userId);
                await BroadcastUserList();
            }
        }

        private async Task BroadcastUserList()
        {
            List<ActiveUserDto> users = _presenceService.GetActiveUsers().Data;
            await Clients.All.SendAsync("UpdateUserList", users);
        }
    }
}
