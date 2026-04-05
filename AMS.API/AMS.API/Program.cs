using AMS.API.Data;
using AMS.API.Extensions;
using AMS.API.Middleware;
using AMS.API.SignalR;
using AMS.DataAccess.Data;
using AMS.Model.Entities.IdentityTables;
using AMS.RecurringScheduler.IRepository;
using AMS.Service.IRepository;
using Asp.Versioning.ApiExplorer;
using Hangfire;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Serilog;
using System;

var builder = WebApplication.CreateBuilder(args);

#region Configure Logging (Serilog)

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Logging.ClearProviders();
builder.Logging.AddSerilog(Log.Logger);

#endregion



#region Register Services
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

builder.Services.AddApplicationServices(builder.Configuration);

#endregion

var app = builder.Build();

#region Configure Middlewares

app.UseMiddleware<CustomExceptionMiddleware>();

//if (app.Environment.IsDevelopment())
{
    var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
    app.UseSwagger();
    app.UseSwaggerUIWithVersioning(provider);
}
app.MapHub<UserPresenceHub>("/userTrackingHub");//.RequireCors("AllowMyOrigin"); ; // Register the SignalR hub at the top level
app.UseHttpsRedirection();
app.UseCors("AllowMyOrigin");
app.UseAuthentication();
app.UseMiddleware<UserPresenceMiddleware>();
app.UseAuthorization();

// Serve static files from wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

// Serve static files from /documents folder
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "documents")),
    RequestPath = "/documents",

});
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(builder.Environment.WebRootPath, "uploads")),
    RequestPath = "/uploads"
});

#endregion

#region Map Controllers

app.MapControllers();
app.UseHangfireDashboard("/ams-dashboard");

RecurringJob.AddOrUpdate<IAssetVerificationService>(
    "asset-verification-reminder-job",
    service => service.SendPendingRemindersJobAsync(),
    builder.Configuration["AssetVerification:ReminderCron"] ?? "0 9 * * *");

#endregion

#region Database Migration and Seeding

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<AppUser>>();
        var roleManager = services.GetRequiredService<RoleManager<AppRole>>();

        await context.Database.MigrateAsync();
        await Seed.SeedUsers(userManager, roleManager);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred during database migration.");
    }
}

#endregion


//app.Lifetime.ApplicationStarted.Register(() =>
//{
//    using var scope = app.Services.CreateScope();
//    var jobs = scope.ServiceProvider.GetRequiredService<IBackgroundJobClient>();

    
//    jobs.Enqueue<ISchedulerLicenseRecurring>(s => s.SendExpiryAlertsAsync("hangfire"));
//});
 
#region Run Application

try
{
    Log.Information("Starting the application...");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "The application failed to start.");
}
finally
{
    Log.CloseAndFlush();
}

#endregion
