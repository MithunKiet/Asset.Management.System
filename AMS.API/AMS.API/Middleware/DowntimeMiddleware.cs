using AMS.Model.Exceptions;
using AMS.Service.IRepository;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AMS.API.Middleware
{
    // ===== Options =====
    public class DowntimeOptions
    {
        public string[] ExemptPaths { get; set; } = Array.Empty<string>();
        public string[] BypassRoles { get; set; } = Array.Empty<string>();
        public TimeSpan CacheTtl { get; set; } = TimeSpan.FromSeconds(30);
        public string MaintenancePath { get; set; } = "/maintenance";
    }

    // ===== Contract =====
    public interface IDowntimeService
    {
        Task<bool> IsDownAsync(string Downtime, int organizationId, int departmentId);
    }

    // ===== Implementation (reuses your IAppSettingService) =====
    public class DowntimeService : IDowntimeService
    {
        private readonly IAppSettingService _appSettings;
        public DowntimeService(IAppSettingService appSettings)
        {
            _appSettings = appSettings;
        }

        public Task<bool> IsDownAsync(string DownTime, int organizationId, int departmentId)
            => Task.FromResult(true);// _appSettings.GetDownTimeValue("DownTime", organizationId, departmentId);
    }

    // ===== Middleware (IMPORTANT: no scoped deps in constructor) =====
    public class DowntimeMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IMemoryCache _cache;
        private readonly DowntimeOptions _options;

        public DowntimeMiddleware(
            RequestDelegate next,
            IMemoryCache cache,
            IOptions<DowntimeOptions> optionsAccessor)
        {
            _next = next;
            _cache = cache;
            _options = optionsAccessor.Value;
        }

        // Inject scoped service here (per-request), NOT in constructor
        public async Task Invoke(HttpContext context, IDowntimeService downtime)
        {

            var path = context.Request.Path.Value ?? string.Empty;

            // Exempt paths
            if (_options.ExemptPaths.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase)))
            {
                await _next(context);
                return;
            }

            // Bypass roles
            //if (context.User?.Identity?.IsAuthenticated == true)
            //{
            //    await _next(context);
            //    return;
            //}

            // Org/Dept claims (fallback to 0)
            int orgId = 0, deptId = 0;
            if (context.User?.Identity?.IsAuthenticated == true)
            {
                var org = context.User.FindFirst("organizationid")?.Value
                          ?? context.User.FindFirst("org_id")?.Value;
                var dep = context.User.FindFirst("departmentid")?.Value
                          ?? context.User.FindFirst("dept_id")?.Value;
                int.TryParse(org, out orgId);
                int.TryParse(dep, out deptId);
            }

            var cacheKey = $"downtime:{orgId}:{deptId}";
            bool? isDown = await _cache.GetOrCreateAsync(cacheKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = _options.CacheTtl;
                return await downtime.IsDownAsync("DownTime", orgId, deptId);
            });

            if (isDown == null || !isDown.Value)
            {

                context.Response.Redirect(_options.MaintenancePath);
                return;
                //}

                //throw new ApiException("⚠️ Application is down for maintenance. Please try again later.");
            }

            await _next(context);
        }
    }

    // ===== Extensions =====
    public static class DowntimeExtensions
    {
        public static IServiceCollection AddDowntime(this IServiceCollection services, Action<DowntimeOptions>? configure = null)
        {
            services.AddMemoryCache();

            // Register the service so DI can resolve IDowntimeService
            services.AddScoped<IDowntimeService, DowntimeService>();

            if (configure != null) services.Configure(configure);
            else services.Configure<DowntimeOptions>(_ => { });

            return services;
        }

        public static IApplicationBuilder UseDowntime(this IApplicationBuilder app)
            => app.UseMiddleware<DowntimeMiddleware>();
    }
}
