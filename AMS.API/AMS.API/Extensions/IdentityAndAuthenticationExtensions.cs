using AMS.DataAccess.Data;
using AMS.Model.Entities.IdentityTables;
using AMS.Model.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace AMS.API.Extensions
{
    public static class IdentityAndAuthenticationExtensions
    {
        public static IServiceCollection AddIdentityAndAuthentication(this IServiceCollection services, IConfiguration config)
        {

            #region Identity Core Configuration
            // Add Identity Core
            services.AddIdentityCore<AppUser>(opt =>
            {
                opt.Password.RequireNonAlphanumeric = false;
            })
            .AddRoles<AppRole>()
            .AddRoleManager<RoleManager<AppRole>>()
            .AddSignInManager<SignInManager<AppUser>>()
            .AddRoleValidator<RoleValidator<AppRole>>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();   
            #endregion

            #region Authentication Configuration
            // Configure JWT Authentication
            var jwtSettings = config.GetSection("JWT").Get<JwtSettings>();
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret));

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(option =>
                {
                    option.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuers = jwtSettings.ValidIssuers,

                        ValidateAudience = true,
                        ValidAudiences = jwtSettings.ValidAudiences,

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["JWT:Secret"])),

                        ValidateLifetime = true
                    };
                    option.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = context =>
                        {
                            // Extract token from the SignalR query string
                            var accessToken = context.Request.Query["access_token"];
                            if (!string.IsNullOrEmpty(accessToken) &&
                                context.HttpContext.Request.Path.StartsWithSegments("/userTrackingHub"))
                            {
                                context.Token = accessToken;
                            }

                            return Task.CompletedTask;
                        },
                        OnAuthenticationFailed = context =>
                        {
                            Console.WriteLine($"Authentication failed: {context.Exception.Message}");
                            return Task.CompletedTask;
                        }
                    };
                });
            #endregion

            #region Authorization Configuration
            // Configure Authorization Policies
            services.AddAuthorization(opt =>
            {
                opt.AddPolicy("RequireSystemAdminRole", policy => policy.RequireRole("SystemAdmin", "SystemAdministrator"));
                // Uncomment and modify the policies as needed
                opt.AddPolicy("RequireAdminRole", policy => policy.RequireRole("Admin"));
                opt.AddPolicy("RequireEndUserRole", policy => policy.RequireRole("EndUser"));
                opt.AddPolicy("RequireViewerRole", policy => policy.RequireRole("Viewer"));
                //opt.AddPolicy("RequireSuperAdminVendorRole", policy => policy.RequireRole("SuperAdmin", "VendorSeller"));
            });
            #endregion

            return services;
        }
    }
}
