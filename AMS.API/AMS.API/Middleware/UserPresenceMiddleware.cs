using AMS.Service.Repository.SignalR;
using System.Security.Claims;

namespace AMS.API.Middleware
{
    public class UserPresenceMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly UserPresenceService _presenceService;

        public UserPresenceMiddleware(RequestDelegate next, UserPresenceService presenceService)
        {
            _next = next;
            _presenceService = presenceService;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (!string.IsNullOrWhiteSpace(userId))
                    _presenceService.UpdateActivity(userId);
            }

            await _next(context);
        }
    }
}
