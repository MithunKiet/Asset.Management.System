using AMS.DataAccess.Data;
using AMS.DataAccess.Functions;
using AMS.Model.Constants;
using AMS.Model.Dto;
using AMS.Model.Entities.Views.RaiesRequest;
using AMS.Service.IRepository;
using AMS.Service.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;


namespace AMS.Service.Notifications
{
    /// <summary>
    /// Sends "Raise Request" notification emails to approvers.
    /// </summary>
    public sealed class RaiseRequestEmailNotifier
    {
        #region Fields & Ctor
        private readonly ApplicationDbContext _db;
        private readonly IMailNotifyService _mailService;
        private readonly IdentityContextDto _identity;
        private readonly ILogger<RaiseRequestEmailNotifier> _logger;
        private readonly UtilityService _utilityService;

        public RaiseRequestEmailNotifier(ApplicationDbContext db, IdentityContextDto identityContext, IMailNotifyService mailService,
            ILogger<RaiseRequestEmailNotifier> logger, UtilityService utilityService)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _mailService = mailService ?? throw new ArgumentNullException(nameof(mailService));
            _identity = identityContext ?? throw new ArgumentNullException(nameof(identityContext));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _utilityService = utilityService;

        }
        #endregion



        #region Public API for Create Request
        public async Task SendRaiseRequestAsync(string requestNumber, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(requestNumber))
                throw new ArgumentException("Request number is required.", nameof(requestNumber));

            var normalizedReqNo = requestNumber.Trim();

            // Load header
            var header = await _db.V_RaiesRequestHeaders
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.RequestNumber == normalizedReqNo, ct)
                .ConfigureAwait(false);

            if (header is null)
            {
                _logger.LogWarning("Raise request not found for number {RequestNumber}.", normalizedReqNo);
                throw new InvalidOperationException($"Raise request not found for number '{normalizedReqNo}'.");
            }

            // Resolve recipient & CC
            var recipient = await GetRecipientAsync(_db, header, "create", ct).ConfigureAwait(false);
            var ccEmail = await _db.Users
                .AsNoTracking()
                .Where(u => u.Id == _identity.UserId)
                .Select(u => u.UserName)
                .FirstOrDefaultAsync(ct)
                .ConfigureAwait(false);



            // Compose mail
            var subject = ComposeSubject(header);
            var bodyHtml = await RenderRaiseRequestEmailBodyAsync(_db, _identity, header, ct).ConfigureAwait(false);

            var mail = new MailRequestDto
            {
                ToEmail = recipient,
                CcEmails = ccEmail,
                Subject = subject,
                BodyHtml = bodyHtml
            };

            // Send (exceptions handled globally)
            _mailService.SendEmailInBackground(mail);
            _logger.LogInformation("Queued RaiseRequest email for {RequestNumber} to {Recipient}.", normalizedReqNo, recipient);
        }
        #endregion


        #region Subject Composer
        private static string ComposeSubject(ViewRaiseRequestHeader request)
        {
            static string Norm(string s) => string.IsNullOrWhiteSpace(s) ? string.Empty : s.Trim();

            var reqNo = string.IsNullOrWhiteSpace(request.RequestNumber) ? "—" : request.RequestNumber.Trim();
            var user = string.IsNullOrWhiteSpace(request.RequestUser) ? "Unknown User" : request.RequestUser.Trim();
            var dept = string.IsNullOrWhiteSpace(request.DepartmentName) ? "Unknown Department" : request.DepartmentName.Trim();
            var status = Norm(request.RequestStatus);

            var subject = $"Raise Request {reqNo} · {user} · {dept}";
            if (!string.IsNullOrEmpty(status) && !status.Equals("New", StringComparison.OrdinalIgnoreCase))
                subject += $" · {status}";

            return subject;
        }
        #endregion


        #region Recipient Resolution
        private async Task<string> GetRecipientAsync(ApplicationDbContext db, ViewRaiseRequestHeader request, string type, CancellationToken ct = default)
        {
            int[] targetUserId;

            if (string.Equals(type, "create", StringComparison.OrdinalIgnoreCase))
            {
                if (request.DepartmentalApproverUserId.HasValue)
                    targetUserId = new[] { request.DepartmentalApproverUserId.Value };
                else
                    return string.Empty;
            }
            else
            {
                var role = await DatabaseFunctions.GetUserPrimaryRoleAsync(_identity.UserId).ConfigureAwait(false);
                var decisionLabel = await GetDecisionLabelAsync(request).ConfigureAwait(false);

                if (decisionLabel.Contains("Approved"))
                {
                    targetUserId = role switch
                    {
                        UserApprovalRole.DepartmentHead => request.ITDepartmentHODUserId.HasValue ? new[] { request.ITDepartmentHODUserId.Value } : Array.Empty<int>(),
                        UserApprovalRole.ITDepartmentHead => request.AdminApproverUserId.HasValue ? new[] { request.AdminApproverUserId.Value } : Array.Empty<int>(),
                        _ => new[] { request.CreatedBy }
                    };
                }
                else
                {
                    targetUserId = new[] { request.CreatedBy };
                }
            }

            var recipient = await _db.Users
                 .AsNoTracking()
                 .Where(u => targetUserId.Contains(u.Id))
                 .Select(u => u.UserName)
                 .ToListAsync(ct)
                 .ConfigureAwait(false);

            return string.Join(";", recipient);
        }

        private async Task<string> GetCCRecipientAsync(ApplicationDbContext db, ViewRaiseRequestHeader request, string type, CancellationToken ct = default)
        {
            int[] targetUserId;

            var role = await DatabaseFunctions.GetUserPrimaryRoleAsync(_identity.UserId).ConfigureAwait(false);
            var decisionLabel = await GetDecisionLabelAsync(request).ConfigureAwait(false);

            if (decisionLabel.Contains("Approved"))
            {
                targetUserId = role switch
                {
                    UserApprovalRole.DepartmentHead => new[] { request.DepartmentalApproverUserId ?? 0, request.CreatedBy },
                    UserApprovalRole.ITDepartmentHead => new[] { request.DepartmentalApproverUserId ?? 0, request.ITDepartmentHODUserId ?? 0, request.CreatedBy },
                    _ => new[] { request.AdminApproverUserId ?? 0, request.ITDepartmentHODUserId ?? 0, request.DepartmentalApproverUserId ?? 0, request.CreatedBy },
                };
            }
            else
            {
                targetUserId = role switch
                {
                    UserApprovalRole.DepartmentHead => new[] { request.DepartmentalApproverUserId ?? 0 },
                    UserApprovalRole.ITDepartmentHead => new[] { request.DepartmentalApproverUserId ?? 0, request.ITDepartmentHODUserId ?? 0 },
                    _ => new[] { request.AdminApproverUserId ?? 0, request.ITDepartmentHODUserId ?? 0, request.DepartmentalApproverUserId ?? 0 },
                };
            }

            var ccEmails = await _db.Users
                 .AsNoTracking()
                 .Where(u => targetUserId.Contains(u.Id) && u.Id != 0)
                 .Select(u => u.UserName)
                 .ToListAsync(ct)
                 .ConfigureAwait(false);

            return string.Join(";", ccEmails);
        }
        #endregion



        #region Email Body Renderer
        private static async Task<string> RenderRaiseRequestEmailBodyAsync(ApplicationDbContext db, IdentityContextDto identity, ViewRaiseRequestHeader header, CancellationToken ct)
        {
            ArgumentNullException.ThrowIfNull(header);

            // Requester (current user creating the request)
            var requester = await db.Users
                .AsNoTracking()
                .Where(u => u.Id == identity.UserId)
                .Select(u => new { u.FirstName, u.LastName })
                .FirstOrDefaultAsync(ct)
                .ConfigureAwait(false);

            // Items
            var items = await db.V_RaiesRequestDetails
                .AsNoTracking()
                .Where(d => d.RaiesRequestHeaderId == header.Id && d.IsActive && !d.IsDeleted)
                .OrderBy(d => d.ItemType).ThenBy(d => d.ItemName)
                .Select(d => new { d.ItemType, d.ItemName, d.Quantity, d.Remarks })
                .ToListAsync(ct)
                .ConfigureAwait(false);

            static string Enc(string s) => HtmlEncoder.Default.Encode(s ?? string.Empty);
            static string Dash(string s) => string.IsNullOrWhiteSpace(s) ? "—" : s.Trim();

            var reqNo = Dash(header.RequestNumber);
            var requestedBy = requester is null ? "—" : Dash($"{requester.FirstName} {requester.LastName}");
            var reqDate = header.RequestDate == default
                ? "—"
                : header.RequestDate.ToString("dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture);

            // Build item rows
            var rows = new StringBuilder(capacity: Math.Max(256, Math.Max(1, items.Count) * 96));
            foreach (var it in items)
            {
                rows.AppendLine($@"<tr>
  <td style=""border:1px solid #e5e7eb;padding:6px;"">{Enc(it.ItemType)}</td>
  <td style=""border:1px solid #e5e7eb;padding:6px;"">{Enc(it.ItemName)}</td>
  <td style=""border:1px solid #e5e7eb;padding:6px; text-align:right;"">{it.Quantity}</td>
  <td style=""border:1px solid #e5e7eb;padding:6px;"">{Enc(it.Remarks)}</td>
</tr>");
            }

            // Header/Footer helpers (table-based; email-safe)
            static string RenderHeaderBanner(string title) => $@"
<table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""border-collapse:collapse;background:#000000;"">
  <tr>
    <td align=""center"" style=""padding:14px 8px;"">
      <span style=""font-family:Segoe UI,Arial,sans-serif;font-size:24px;line-height:28px;font-weight:700;color:#ffffff;"">{HtmlEncoder.Default.Encode(title)}</span>
    </td>
  </tr>
</table>";

            static string RenderNote() => @"
<div style=""margin-top:0px;font-size:12px;color:#6b7280;font-family:Segoe UI,Arial,sans-serif;padding:5px"">
  <strong>Note:- This is an auto-generated mail from the Leave System, please do not reply.</strong>
</div>";

            static string RenderFooterBanner(string text) => $@"
<table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""border-collapse:collapse;background:#e5e5e5;"">
  <tr>
    <td align=""center"" style=""padding:12px 8px;"">
      <span style=""font-family:Segoe UI,Arial,sans-serif;font-size:18px;line-height:22px;font-weight:700;color:#333333;"">{HtmlEncoder.Default.Encode(text)}</span>
    </td>
  </tr>
</table>";

            // Body wrapper/card
            const string CardTableStart = @"
<table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""border-collapse:collapse;background:#f6f7f9;"">
  <tr>
    <td align=""center"" style=""padding:16px;"">
      <table role=""presentation"" width=""720"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""width:100%;border-collapse:collapse;background:#ffffff;border:1px solid #e5e7eb;border-radius:8px;"">
        <tr>
          <td style=""padding:16px;"">";

            const string CardTableEnd = @"
          </td>
        </tr>
      </table>
    </td>
  </tr>
</table>";

            // Content
            var content = new StringBuilder(1024);
            content.AppendLine($@"
<div style=""font-family:Segoe UI,Arial,sans-serif;margin:0;padding:0;color:#111111;"">
  <div style=""margin:0 0 8px 0;font-size:18px;font-weight:700;"">New Raise Request</div>
  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Request No:</span> <span style=""font-weight:600;"">{Enc(reqNo)}</span></div>
  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Requested By:</span> <span style=""font-weight:600;"">{Enc(requestedBy)}</span></div>
  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Request Date:</span> <span style=""font-weight:600;"">{Enc(reqDate)}</span></div>");

            if (rows.Length > 0)
            {
                content.AppendLine(@"
  <div style=""height:1px;background:#e5e7eb;margin:12px 0;""></div>
  <div style=""margin:0 0 8px 0;font-size:18px;font-weight:700;"">Requested Items</div>
  <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""border-collapse:collapse;width:100%;"">
    <thead>
      <tr>
        <th align=""left"" style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;"">Type</th>
        <th align=""left"" style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;"">Item</th>
        <th align=""right"" style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;"">Qty</th>
        <th align=""left"" style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;"">Remarks</th>
      </tr>
    </thead>
    <tbody>");
                content.Append(rows);
                content.AppendLine(@"
    </tbody>
  </table>");
            }

            content.AppendLine("</div>");

            // Assemble
            var sb = new StringBuilder(6000);
            sb.AppendLine("<!DOCTYPE html>")
              .AppendLine("<html lang=\"en\">")
              .AppendLine("<head>")
              .AppendLine("  <meta charset=\"utf-8\">")
              .AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">")
              .AppendLine("  <title>Raise Request</title>")
              .AppendLine("</head>")
              .AppendLine("<body style=\"margin:0;padding:0;background:#f6f7f9;\">")
              .AppendLine(RenderHeaderBanner("Haier AMS Portal"))
              .AppendLine(CardTableStart)
              .Append(content)
              .AppendLine(CardTableEnd)
              .AppendLine(RenderFooterBanner("Haier Asset Management System Portal"))
              .AppendLine(RenderNote())
              .AppendLine("</body>")
              .AppendLine("</html>");

            return sb.ToString();
        }
        #endregion





        #region NotifyApprovalDecision
        public async Task NotifyApprovalDecisionAsync(string requestNumber, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(requestNumber))
                throw new ArgumentException("Request number is required.", nameof(requestNumber));

            var normalizedReqNo = requestNumber.Trim();

            // Load header
            var header = await _db.V_RaiesRequestHeaders
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.RequestNumber == normalizedReqNo, ct)
                .ConfigureAwait(false);

            if (header is null)
            {
                _logger.LogWarning("Raise request not found for number {RequestNumber}.", normalizedReqNo);
                throw new InvalidOperationException($"Raise request not found for number '{normalizedReqNo}'.");
            }

            // Resolve recipient & CC
            var recipient = await GetRecipientAsync(_db, header, "notify", ct).ConfigureAwait(false);
            var ccEmail = await GetCCRecipientAsync(_db, header, "notify", ct).ConfigureAwait(false);
            // 🔹 Remove recipient from CC if present
            if (!string.IsNullOrWhiteSpace(ccEmail) && !string.IsNullOrWhiteSpace(recipient))
            {
                var ccList = ccEmail
                    .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Where(cc => !cc.Equals(recipient, StringComparison.OrdinalIgnoreCase))
                    .Distinct(StringComparer.OrdinalIgnoreCase); // optional: remove duplicates

                ccEmail = string.Join(";", ccList);
            }
            // Compose mail
            var subject = ComposeSubject(header);
            var bodyHtml = await RenderApprovalDecisionRaiseRequestEmailBodyAsync(_db, _identity, header, ct)
                .ConfigureAwait(false);

            var mail = new MailRequestDto
            {
                ToEmail = recipient,
                CcEmails = ccEmail,
                Subject = subject,
                BodyHtml = bodyHtml
            };

            // Send (exceptions are handled by your global handlers)
            _mailService.SendEmailInBackground(mail);
            _logger.LogInformation("Queued RaiseRequest email for {RequestNumber} to {Recipient}.", normalizedReqNo, recipient);
        }
        #endregion


        #region Role-Mapped Accessors
        private async Task<string> GetStageLabelAsync()
        {
            var role = await DatabaseFunctions.GetUserPrimaryRoleAsync(_identity.UserId).ConfigureAwait(false);
            return role switch
            {
                UserApprovalRole.DepartmentHead => "Department Head",
                UserApprovalRole.ITDepartmentHead => "IT Head",
                UserApprovalRole.SuperAdmin => "Admin",
                _ => throw new UnauthorizedAccessException("User role is not authorized for request updates.")
            };
        }

        private async Task<string> GetDecisionLabelAsync(ViewRaiseRequestHeader header)
        {
            var role = await DatabaseFunctions.GetUserPrimaryRoleAsync(_identity.UserId).ConfigureAwait(false);
            return role switch
            {
                UserApprovalRole.DepartmentHead => header.DepartmentalApprovalStatus,
                UserApprovalRole.ITDepartmentHead => header.ITDepartmentHODApprovalStatus,
                UserApprovalRole.SuperAdmin => header.AdminApprovalStatus,
                _ => throw new UnauthorizedAccessException("User role is not authorized for request updates.")
            };
        }

        private async Task<string> GetDecisionRemarkAsync(ViewRaiseRequestHeader header)
        {
            var role = await DatabaseFunctions.GetUserPrimaryRoleAsync(_identity.UserId).ConfigureAwait(false);
            return role switch
            {
                UserApprovalRole.DepartmentHead => header.DepartmentalHODRemarks,
                UserApprovalRole.ITDepartmentHead => header.ITDepartmentHODRemarks,
                UserApprovalRole.SuperAdmin => header.AdminRemarks,
                _ => throw new UnauthorizedAccessException("User role is not authorized for request updates.")
            };
        }
        public async Task<string> ResolveStatusNameByRoleAsync(ViewRaiseRequestDetail request)
        {
            var role = await DatabaseFunctions.GetUserPrimaryRoleAsync(_identity.UserId);
            return role switch
            {
                UserApprovalRole.DepartmentHead => request.DeptApprovalStatusName,
                UserApprovalRole.ITDepartmentHead => request.ITHeadApprovalStatusName,
                UserApprovalRole.SuperAdmin => request.AdminApprovalStatusName,
                _ => null
            };
        }

        private async Task<DateTime> GetDecidedOnUtcAsync(ViewRaiseRequestHeader header)
        {
            var role = await DatabaseFunctions.GetUserPrimaryRoleAsync(_identity.UserId).ConfigureAwait(false);
            return role switch
            {
                UserApprovalRole.DepartmentHead => header.DepartmentalApprovalDate
                   ?? throw new InvalidOperationException("DepartmentalApprovalDate is not set."),
                UserApprovalRole.ITDepartmentHead => header.ITDepartmentHODApprovalDate
                    ?? throw new InvalidOperationException("ITDepartmentHODApprovalDate is not set."),
                UserApprovalRole.SuperAdmin => header.AdminApprovalDate
                    ?? throw new InvalidOperationException("AdminApprovalDate is not set."),
                _ => throw new UnauthorizedAccessException("User role is not authorized for request updates.")
            };
        }
        #endregion


        #region Email Rendering
        private async Task<string> RenderApprovalDecisionRaiseRequestEmailBodyAsync(ApplicationDbContext db, IdentityContextDto identity, ViewRaiseRequestHeader header, CancellationToken ct)
        {
            // 🔹 Resolve role-scoped values
            var decisionLabel = await GetDecisionLabelAsync(header).ConfigureAwait(false);
            var approverRemarks = await GetDecisionRemarkAsync(header).ConfigureAwait(false);
            var decidedOnUtc = await GetDecidedOnUtcAsync(header).ConfigureAwait(false);

            // 🔹 Requester (raised by)
            var requester = await db.Users
                .AsNoTracking()
                .Where(u => u.Id == header.CreatedBy)
                .Select(u => new { u.FirstName, u.LastName })
                .FirstOrDefaultAsync(ct)
                .ConfigureAwait(false);

            // 🔹 Approver (current user)
            var approver = await db.Users
                .AsNoTracking()
                .Where(u => u.Id == identity.UserId)
                .Select(u => new { u.FirstName, u.LastName })
                .FirstOrDefaultAsync(ct)
                .ConfigureAwait(false);

            // 🔹 Requested items
            var rawItems = await GetRequestDetailsByRoleAsync(header.Id);
            var items = await Task.WhenAll(rawItems.Select(async d => new
            {
                d.DeptApprovalStatusName,
                d.ITHeadApprovalStatusName,
                d.ItemType,
                d.ItemName,
                d.Quantity,
                d.Remarks
            }));

            // 🔹 Helper functions
            static string Enc(string s) => HtmlEncoder.Default.Encode(s ?? string.Empty);
            static string Dash(string s) => string.IsNullOrWhiteSpace(s) ? "—" : s.Trim();

            // 🔹 Resolve display values
            var reqNo = Dash(header.RequestNumber);
            var requestedBy = requester is null ? "—" : Dash($"{requester.FirstName} {requester.LastName}");
            var reqDate = header.RequestDate == default
                ? "—"
                : header.RequestDate.ToString("dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture);
            var decidedLocal = TimeZoneInfo.ConvertTimeFromUtc(decidedOnUtc, TimeZoneInfo.Local)
                .ToString("dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture);
            var approverName = approver is null ? "—" : Dash($"{approver.FirstName} {approver.LastName}");

            var decisionHtmlColor =
                decisionLabel.Contains("Approved", StringComparison.OrdinalIgnoreCase) ||
                decisionLabel.Contains("Completed", StringComparison.OrdinalIgnoreCase)
                    ? "#065f46" // Green for Approved/Completed
                    : decisionLabel.Contains("Rejected", StringComparison.OrdinalIgnoreCase)
                    ? "#7f1d1d" // Red for Rejected
                    : "#92400e";   // Amber for On Hold / Others


            // 🔹 Build item rows
            var rows = new StringBuilder(capacity: Math.Max(256, Math.Max(1, items.Length) * 96));
            foreach (var it in items)
            {
                rows.AppendLine($@"
          <tr>
            <td style=""border:1px solid #e5e7eb;padding:6px;"">{Enc(it.ItemType)}</td>
            <td style=""border:1px solid #e5e7eb;padding:6px;"">{Enc(it.ItemName)}</td>
            <td style=""border:1px solid #e5e7eb;padding:6px; text-align:right;"">{it.Quantity}</td>
            <td style=""border:1px solid #e5e7eb;padding:6px;"">{Enc(it.DeptApprovalStatusName)}</td>
            <td style=""border:1px solid #e5e7eb;padding:6px;"">{Enc(it.ITHeadApprovalStatusName)}</td>
            <td style=""border:1px solid #e5e7eb;padding:6px;"">{Enc(it.Remarks)}</td>
          </tr>");
            }

            // 🔹 Header & Footer banners
            static string RenderHeaderBanner(string title) => $@"
              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""border-collapse:collapse;background:#000000;"">
                <tr>
                  <td align=""center"" style=""padding:14px 8px;"">
                    <span style=""font-family:Segoe UI,Arial,sans-serif;font-size:24px;line-height:28px;font-weight:700;color:#ffffff;"">
                      {HtmlEncoder.Default.Encode(title)}
                    </span>
                  </td>
                </tr>
              </table>";

            static string RenderNote() => @"
              <div style=""margin-top:0px;font-size:12px;color:#6b7280;font-family:Segoe UI,Arial,sans-serif;padding:5px"">
                <strong>Note:- This is an auto-generated mail from the Leave System, please do not reply.</strong>
              </div>";

            static string RenderFooterBanner(string text) => $@"
              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""border-collapse:collapse;background:#e5e5e5;"">
                <tr>
                  <td align=""center"" style=""padding:12px 8px;"">
                    <span style=""font-family:Segoe UI,Arial,sans-serif;font-size:18px;line-height:22px;font-weight:700;color:#333333;"">
                      {HtmlEncoder.Default.Encode(text)}
                    </span>
                  </td>
                </tr>
              </table>";

            // 🔹 Card wrappers
            const string CardTableStart = @"
              <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""border-collapse:collapse;background:#f6f7f9;"">
                <tr>
                  <td align=""center"" style=""padding:16px;"">
                    <table role=""presentation"" width=""720"" cellspacing=""0"" cellpadding=""0"" border=""0"" 
                           style=""width:100%;border-collapse:collapse;background:#ffffff;border:1px solid #e5e7eb;border-radius:8px;"">
                      <tr>
                        <td style=""padding:16px;"">";

            const string CardTableEnd = @"
                        </td>
                      </tr>
                    </table>
                  </td>
                </tr>
              </table>";

            // 🔹 Content (approval decision)
            var content = new StringBuilder(1400);
            content.AppendLine($@"
                <div style=""font-family:Segoe UI,Arial,sans-serif;margin:0;padding:0;color:#111111;"">
                  <div style=""margin:0 0 8px 0;font-size:18px;font-weight:700;"">Raise Request Decision</div>

                  <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" 
                         style=""border-collapse:collapse;margin:8px 0 12px 0;"">
                    <tr>
                      <td style=""padding:8px;border-left:4px solid {decisionHtmlColor};background:#f9fafb;"">
                        <div style=""font-size:16px;font-weight:700;color:{decisionHtmlColor};"">{Enc(decisionLabel)}</div>
                        <div style=""font-size:13px;color:#374151;margin-top:2px;"">
                          Stage: <strong>{Enc(await GetStageLabelAsync().ConfigureAwait(false))}</strong> &nbsp;•&nbsp;
                          By: <strong>{Enc(approverName)}</strong> &nbsp;•&nbsp;
                          On: <strong>{Enc(decidedLocal)}</strong>
                        </div>
                        {(string.IsNullOrWhiteSpace(approverRemarks) ? "" : $@"<div style=""font-size:13px;color:#374151;margin-top:6px;"">
                          Remarks: {Enc(approverRemarks)}
                        </div>")}
                      </td>
                    </tr>
                  </table>

                  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Request No:</span> 
                    <span style=""font-weight:600;"">{Enc(reqNo)}</span></div>
                  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Requested By:</span> 
                    <span style=""font-weight:600;"">{Enc(requestedBy)}</span></div>
                  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Request Date:</span> 
                    <span style=""font-weight:600;"">{Enc(reqDate)}</span></div>");

            if (rows.Length > 0)
            {
                content.AppendLine(@"
                  <div style=""height:1px;background:#e5e7eb;margin:12px 0;""></div>
                  <div style=""margin:0 0 8px 0;font-size:18px;font-weight:700;"">Requested Items</div>
                  <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" 
                         style=""border-collapse:collapse;width:100%;"">
                    <thead>
                      <tr>
                        <th align=""left""  style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;"">Type</th>
                        <th align=""left""  style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;"">Item</th>
                        <th align=""right"" style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;"">Qty</th>
                        <th align=""left""  style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;"">Dept. Status</th>
                        <th align=""left""  style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;"">IT Head Status</th>
                        <th align=""left""  style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;"">Remarks</th>
                      </tr>
                    </thead>
                    <tbody>");
                content.Append(rows);
                content.AppendLine(@"</tbody></table>");
            }

            content.AppendLine("</div>");

            // 🔹 Assemble final HTML
            var sb = new StringBuilder(6000);
            sb.AppendLine("<!DOCTYPE html>")
              .AppendLine("<html lang=\"en\">")
              .AppendLine("<head>")
              .AppendLine("  <meta charset=\"utf-8\">")
              .AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">")
              .AppendLine("  <title>Raise Request Decision</title>")
              .AppendLine("</head>")
              .AppendLine("<body style=\"margin:0;padding:0;background:#f6f7f9;\">")
              .AppendLine(RenderHeaderBanner("Haier AMS Portal"))
              .AppendLine(CardTableStart)
              .Append(content)
              .AppendLine(CardTableEnd)
              .AppendLine(RenderFooterBanner("Haier Asset Management System Portal"))
              .AppendLine(RenderNote())
              .AppendLine("</body>")
              .AppendLine("</html>");

            return sb.ToString();
        }

        private async Task<List<ViewRaiseRequestDetail>> GetRequestDetailsByRoleAsync(int raiesRequestHeaderId, CancellationToken ct = default)
        {
            // 🔹 1. Get current user with department info
            var user = await _utilityService
                .GetUserByIdAsync(_identity.UserId.ToString())
                .ConfigureAwait(false);

            var isInITDepartment = string.Equals(user?.DepartmentName, "IT", StringComparison.OrdinalIgnoreCase);

            // 🔹 2. Get request header (no tracking for performance)
            var header = await _db.RaiesRequestHeaders
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.Id == raiesRequestHeaderId, ct)
                .ConfigureAwait(false);

            if (header is null)
                return new List<ViewRaiseRequestDetail>(0); // no header → no details

            // 🔹 3. Check if same HOD (Department vs IT)
            var isSameHOD = header.DepartmentalApproverUserId == header.ITDepartmentHODUserId;

            // 🔹 4. Get role of current user
            var role = await DatabaseFunctions
                .GetUserPrimaryRoleAsync(_identity.UserId, ct)
                .ConfigureAwait(false);

            // 🔹 5. Base query (read-only, filtered by header)
            IQueryable<ViewRaiseRequestDetail> query = _db.V_RaiesRequestDetails
                .AsNoTracking()
                .Where(d => !d.IsDeleted && d.RaiesRequestHeaderId == raiesRequestHeaderId);

            // 🔹 6. Apply role-based filters
            switch (role)
            {
                case UserApprovalRole.ITDepartmentHead when !isSameHOD:
                    query = query.Where(d => d.DeptStatusId == 4); // only approved by Dept Head
                    break;

                case UserApprovalRole.SuperAdmin:
                    query = query.Where(d => d.ITHeadStatusId == 4); // only approved by IT Head
                    break;

                    // default → DepartmentHead or other roles: no extra filter
            }

            // 🔹 7. Execute query
            return await query.ToListAsync(ct).ConfigureAwait(false);
        }
        #endregion





    }

}