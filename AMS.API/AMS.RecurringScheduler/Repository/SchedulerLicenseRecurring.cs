using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.Alerts;
using AMS.Model.Dto.BackgroundJobs.LicenseExpiry;
using AMS.Model.Settings;
using AMS.RecurringScheduler.IRepository;
using Dapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Data;
using System.Globalization;
using System.Net;
using System.Net.Mail;

namespace AMS.RecurringScheduler.Repository
{
    public class SchedulerLicenseRecurring : ISchedulerLicenseRecurring
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SchedulerLicenseRecurring> _logger;
        private readonly IConfiguration _config;
        private readonly IHostingEnvironment _hostingEnvironment;
        private readonly ISchedulerMailService _mail;
        public MailSettings _mailSettings { get; }

        public SchedulerLicenseRecurring(
            ApplicationDbContext context,
            ILogger<SchedulerLicenseRecurring> logger,
            IOptions<MailSettings> mailSettings,
            IConfiguration config,
            IHostingEnvironment hostingEnvironment,
            ISchedulerMailService mail)
        {
            _context = context;
            _logger = logger;
            _mailSettings = mailSettings.Value;
            _config = config;
            _hostingEnvironment = hostingEnvironment;
            _mail = mail;
        }

        public void NotifySystemAdmin()
        {
            _logger.LogInformation("Continuations will start soon...");
        }

        public async Task<int> SendExpiryAlertsAsync(string triggeredBy = "system")
        {
            try
            {
                _logger.LogInformation("Expiry alert process started. TriggeredBy: {TriggeredBy}", triggeredBy);

                var organizations = await GetOrganizationsAsync(); // ✅ FIX

                int totalSent = 0;

                foreach (var organization in organizations)
                {


                    var recipients = await GetAlertRecipientsAsync(organization);


                    if (!recipients.Any())
                    {
                        _logger.LogInformation("No recipients for OrgId: {OrgId}", organization);
                        continue; // ✅ don't stop loop
                    }
                    var first = recipients.FirstOrDefault();

                    if (first == null || !first.AlertIsActive)
                    {
                        _logger.LogInformation("No active alert configuration found");
                        continue; // ✅ FIX: don't break loop
                    }
                     

                    var dueList = (await GetSoftwareExpiryAlertsAsync(organization)).ToList();

                    if (dueList.Count == 0)
                    {
                        _logger.LogInformation("No expiry alerts for OrgId: {OrgId}", organization);
                        continue;
                    }

                    // ✅ Build TO / CC from DB
                    var toEmails = recipients
                        .Where(x => x.RecipientType == 1)
                        .Select(x => x.OfficialEmail)
                        .ToList();

                    var ccEmails = recipients
                        .Where(x => x.RecipientType == 2)
                        .Select(x => x.OfficialEmail)
                        .ToList();

                    if (toEmails.Count == 0)
                    {
                        _logger.LogWarning("No TO recipients for OrgId: {OrgId}", organization);
                        continue;
                    }

                    var (subject, body) = EmailBuilder.Build(dueList);

                    _mail.SendEmailInBackground(new MailRequest
                    {
                        ToEmails = toEmails,
                        CCEmails = ccEmails,
                        Subject = subject,
                        Body = body,
                        OrganizationId = organization,
                    });

                    await Task.WhenAll(dueList.Select(r =>
                        LogSentAsync(r.SoftwareId, r.ToDate, r.Stage, triggeredBy)));

                    totalSent += dueList.Count;

                    _logger.LogInformation("Expiry alerts sent for OrgId: {OrgId}, Count: {Count}", organization, dueList.Count);
                }

                return totalSent; // ✅ return after loop
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SendExpiryAlertsAsync");
                throw;
            }
        }
        private async Task<IEnumerable<SoftwareExpiryDto>> GetSoftwareExpiryAlertsAsync(int organizationId)
        {
            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var parameters = new DynamicParameters();
            parameters.Add("@OrganizationId", organizationId, DbType.Int32);

            return await conn.QueryAsync<SoftwareExpiryDto>(
                "dbo.sp_ProcessSoftwareExpiryAlerts",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }


        private async Task<IEnumerable<AlertRecipientDto>> GetAlertRecipientsAsync(int organizationId)
        {
            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            return await conn.QueryAsync<AlertRecipientDto>(
                 "dbo.sp_GetAlertRecipientsByAlert",
                 new { AlertCode = "LICENSE_EXPIRY", OrganizationId = organizationId },
                 commandType: CommandType.StoredProcedure
             );
        }


        private async Task<IEnumerable<int>> GetOrganizationsAsync()
        {
            var orgIds = await _context.OrganizationMasters
                .Where(o => o.IsActive && !o.IsDeleted)
                .Select(o => o.Id)
                .ToListAsync();

            return orgIds;
        }

        private async Task LogSentAsync(int softwareId, DateTime toDate, string stage, string? sentBy)
        {
            var p = new DynamicParameters();
            p.Add("@SoftwareId", softwareId);
            p.Add("@ToDate", toDate.Date);
            p.Add("@Stage", stage);
            p.Add("@SentBy", sentBy);

            using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await conn.ExecuteAsync("dbo.SP_LogSoftwareExpirySent", p, commandType: CommandType.StoredProcedure);
        }
          
        public static class EmailBuilder
        {
            public static (string Subject, string Body) Build(List<SoftwareExpiryDto> list)
            {
                var ordered = list
                    .OrderBy(x => x.ToDate)
                    .ThenBy(x => x.SoftwareName)
                    .ToList();

                var reportDate = DateTime.Today;
                var upcomingCount = ordered.Count(x => x.Stage.StartsWith("D-"));
                var todayCount = ordered.Count(x => x.Stage == "0");
                var overdueCount = ordered.Count(x => x.Stage.StartsWith("+"));
                var rows = string.Join("", ordered.Select(BuildRow));
                var subject = $"Expiry Alerts ({ordered.Count}) - {reportDate:dd-MM-yyyy}";
                var body = $@"
            <div style='margin:0;padding:24px;background-color:#f3f6fb;font-family:Segoe UI,Arial,sans-serif;color:#111827;'>
                <div style='max-width:1040px;margin:0 auto;background:#ffffff;border:1px solid #dbe3ee;border-radius:12px;overflow:hidden;'>
                    <div style='padding:24px 32px;background:#0f172a;color:#ffffff;'>
                        <div style='font-size:12px;letter-spacing:1px;text-transform:uppercase;opacity:0.75;'>AMS Notification</div>
                        <h2 style='margin:8px 0 6px;font-size:24px;line-height:32px;font-weight:600;'>Software License Expiry Alerts</h2>
                        <p style='margin:0;font-size:14px;line-height:22px;color:#cbd5e1;'>Report generated on <b style='color:#ffffff;'>{reportDate:dd-MM-yyyy}</b></p>
                    </div>
                    <div style='padding:24px 32px;'>
                        <p style='margin:0 0 18px;font-size:14px;line-height:22px;color:#475569;'>Please review the license records below and take the necessary action for renewals or overdue items.</p>
                        <table role='presentation' style='width:100%;border-collapse:separate;border-spacing:0 12px;margin:0 0 20px;'>
                            <tr>
                                <td style='width:33.33%;padding-right:12px;'>
                                    <div style='padding:16px 18px;border:1px solid #e2e8f0;border-radius:10px;background:#fff7ed;'>
                                        <div style='font-size:12px;text-transform:uppercase;letter-spacing:0.6px;color:#9a3412;'>Upcoming</div>
                                        <div style='margin-top:6px;font-size:24px;font-weight:700;color:#c2410c;'>{upcomingCount}</div>
                                    </div>
                                </td>
                                <td style='width:33.33%;padding:0 6px;'>
                                    <div style='padding:16px 18px;border:1px solid #e2e8f0;border-radius:10px;background:#fff1f2;'>
                                        <div style='font-size:12px;text-transform:uppercase;letter-spacing:0.6px;color:#9f1239;'>Expiring Today</div>
                                        <div style='margin-top:6px;font-size:24px;font-weight:700;color:#be123c;'>{todayCount}</div>
                                    </div>
                                </td>
                                <td style='width:33.33%;padding-left:12px;'>
                                    <div style='padding:16px 18px;border:1px solid #e2e8f0;border-radius:10px;background:#fef2f2;'>
                                        <div style='font-size:12px;text-transform:uppercase;letter-spacing:0.6px;color:#991b1b;'>Overdue</div>
                                        <div style='margin-top:6px;font-size:24px;font-weight:700;color:#b91c1c;'>{overdueCount}</div>
                                    </div>
                                </td>
                            </tr>
                        </table>
                        <div style='border:1px solid #e2e8f0;border-radius:10px;overflow:hidden;'>
                            <table role='presentation' style='width:100%;border-collapse:collapse;'>
                                <thead>
                                    <tr style='background:#f8fafc;'>
                                        <th align='left' style='padding:14px 16px;border-bottom:1px solid #e2e8f0;font-size:12px;font-weight:700;color:#475569;text-transform:uppercase;letter-spacing:0.6px;'>Software</th>
                                        <th align='left' style='padding:14px 16px;border-bottom:1px solid #e2e8f0;font-size:12px;font-weight:700;color:#475569;text-transform:uppercase;letter-spacing:0.6px;'>Code</th>
                                        <th align='left' style='padding:14px 16px;border-bottom:1px solid #e2e8f0;font-size:12px;font-weight:700;color:#475569;text-transform:uppercase;letter-spacing:0.6px;'>Vendor</th>
                                        <th align='left' style='padding:14px 16px;border-bottom:1px solid #e2e8f0;font-size:12px;font-weight:700;color:#475569;text-transform:uppercase;letter-spacing:0.6px;'>Expiry Date</th>
                                        <th align='right' style='padding:14px 16px;border-bottom:1px solid #e2e8f0;font-size:12px;font-weight:700;color:#475569;text-transform:uppercase;letter-spacing:0.6px;'>Cost</th>
                                        <th align='center' style='padding:14px 16px;border-bottom:1px solid #e2e8f0;font-size:12px;font-weight:700;color:#475569;text-transform:uppercase;letter-spacing:0.6px;'>Stage</th>
                                    </tr>
                                </thead>
                                <tbody>{rows}</tbody>
                            </table>
                        </div>
                    </div>
                </div>
            </div>";

                return (subject, body);
            }

            private static string BuildRow(SoftwareExpiryDto r) => $@"
        <tr>
            <td style='padding:14px 16px;border-bottom:1px solid #e2e8f0;font-size:14px;color:#0f172a;font-weight:600;'>{Fmt.E(r.SoftwareName)}</td>
            <td style='padding:14px 16px;border-bottom:1px solid #e2e8f0;font-size:13px;color:#334155;'>{Fmt.E(r.SoftwareCode)}</td>
            <td style='padding:14px 16px;border-bottom:1px solid #e2e8f0;font-size:13px;color:#334155;'>{Fmt.E(r.VendorName)}</td>
            <td style='padding:14px 16px;border-bottom:1px solid #e2e8f0;font-size:13px;color:#334155;white-space:nowrap;'>{Fmt.D(r.ToDate)}</td>
            <td align='right' style='padding:14px 16px;border-bottom:1px solid #e2e8f0;font-size:13px;color:#334155;white-space:nowrap;'>{Fmt.Cost(r.Cost)}</td>
            <td align='center' style='padding:14px 16px;border-bottom:1px solid #e2e8f0;'>{Fmt.StageBadge(r.Stage)}</td>
        </tr>";
        }

        public static class Fmt
        {
            public static string E(string? s) => WebUtility.HtmlEncode(s ?? "");
            public static string D(DateTime dt) => dt.ToString("dd-MM-yyyy");

            public static string Cost(string? cost)
            {
                if (string.IsNullOrWhiteSpace(cost)) return "";
                return decimal.TryParse(cost, NumberStyles.Any, CultureInfo.InvariantCulture, out var v)
                    ? v.ToString("N2")
                    : E(cost);
            }

            public static string StageBadge(string stage)
            {
                string bg;
                string color = "#FFFFFF"; // default text: white

                if (stage.StartsWith("D-")) // upcoming
                {
                    var days = int.Parse(stage.Replace("D-", ""));

                    if (days <= 5)
                    {
                        bg = "#D97706";       // amber-600 (urgent)
                        color = "#FFFFFF";
                    }
                    else if (days <= 15)
                    {
                        bg = "#F59E0B";       // amber-500 (warning)
                        color = "#1F2937";    // dark text for contrast
                    }
                    else if (days <= 30)
                    {
                        bg = "#FBBF24";       // amber-400 (attention)
                        color = "#1F2937";
                    }
                    else
                    {
                        bg = "#FDE68A";       // amber-200 (informational)
                        color = "#92400E";    // amber-800 text
                    }
                }
                else if (stage.StartsWith("+")) // overdue
                {
                    var days = int.Parse(stage.Replace("+", ""));

                    if (days <= 5)
                    {
                        bg = "#DC2626";       // red-600 (overdue)
                    }
                    else if (days <= 30)
                    {
                        bg = "#B91C1C";       // red-700 (serious)
                    }
                    else
                    {
                        bg = "#7F1D1D";       // red-900 (critical overdue)
                    }
                }
                else if (stage == "0")
                {
                    bg = "#BE123C";           // rose-700 (expires today)
                }
                else
                {
                    bg = "#E5E7EB";           // gray-200 (neutral/unknown)
                    color = "#374151";        // gray-700 text
                }

                return $"<span style='display:inline-block;padding:2px 10px;border-radius:4px;background:{bg};color:{color};font-weight:600;font-size:12px;letter-spacing:0.3px'>{stage}</span>";

            }
        }
    }
}
