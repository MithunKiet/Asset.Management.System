using AMS.API.SignalR;
using AMS.Model.Settings;
using AMS.Service.Repository.SignalR;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;

namespace AMS.API.Background
{
    public class UserPresenceCleanupService : BackgroundService
    {
        private readonly UserPresenceService _presenceService;
        private readonly IHubContext<UserPresenceHub> _hubContext;
        private readonly TimeSpan _inactivityTimeout;
        private readonly TimeSpan _cleanupInterval;

        public UserPresenceCleanupService(
            UserPresenceService presenceService,
            IHubContext<UserPresenceHub> hubContext,
            IOptions<UserPresenceSettings> settings)
        {
            _presenceService = presenceService;
            _hubContext = hubContext;
            _inactivityTimeout = TimeSpan.FromSeconds(settings.Value.IdleTimeoutSeconds);
            _cleanupInterval = TimeSpan.FromSeconds(settings.Value.CleanupIntervalSeconds);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                _presenceService.CleanInactiveUsers(_inactivityTimeout);

                var activeUsers = _presenceService.GetActiveUsers().Data;
                await _hubContext.Clients.All.SendAsync("UpdateUserList", activeUsers, cancellationToken: stoppingToken);

                await Task.Delay(_cleanupInterval, stoppingToken);
            }
        }
    }
}
