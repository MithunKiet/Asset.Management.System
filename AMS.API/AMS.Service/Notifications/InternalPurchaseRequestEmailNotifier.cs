using System.Data;
using System.Text;
using System.Text.Encodings.Web;
using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Service.IRepository;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AMS.Service.Notifications
{
    public sealed class InternalPurchaseRequestEmailNotifier
    {
        private readonly IConfiguration _config;
        private readonly ApplicationDbContext _db;
        private readonly IMailNotifyService _mailService;
        private readonly IdentityContextDto _identity;
        private readonly ILogger<InternalPurchaseRequestEmailNotifier> _logger;

        public InternalPurchaseRequestEmailNotifier(
            IConfiguration config,
            ApplicationDbContext db,
            IdentityContextDto identityContext,
            IMailNotifyService mailService,
            ILogger<InternalPurchaseRequestEmailNotifier> logger)
        {
            _config = config;
            _db = db;
            _mailService = mailService;
            _identity = identityContext;
            _logger = logger;
        }

        public async Task SendCreateNotificationAsync(int requestId)
        {
            try
            {
                // 1. Fetch request details
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await connection.OpenAsync();

                var requestQuery = "SELECT * FROM V_InternalPurchaseRequests WHERE Id = @Id;";
                var requestInfo = await connection.QueryFirstOrDefaultAsync(requestQuery, new { Id = requestId });

                if (requestInfo == null)
                {
                    _logger.LogWarning($"Request {requestId} not found for notification.");
                    return;
                }

                // 2. Determine L1 Approver recipient
                var l1ApproverId = await connection.QueryFirstOrDefaultAsync<int?>(
                    "SELECT TOP 1 ApproverUserId FROM IPR_ApprovalConfig WHERE ApprovalLevel = 1 AND IsActive = 1 AND IsDeleted = 0"
                );

                if (!l1ApproverId.HasValue)
                {
                    _logger.LogWarning($"Could not find L1 approver for Internal Purchase Request {requestId}.");
                    return;
                }

                var recipientEmail = await GetUserEmailAsync(l1ApproverId.Value);
                if (string.IsNullOrWhiteSpace(recipientEmail))
                {
                    _logger.LogWarning($"Email address not found for L1 approver (User ID: {l1ApproverId.Value}).");
                    return;
                }

                var ccEmail = await GetUserEmailAsync(_identity.UserId); // Send copy to creator

                var subject = $"Action Required: Internal Purchase Request {requestInfo.RequestCode} created by {requestInfo.CreatedByUser}";
                var bodyHtml = BuildEmailBody("New Internal Purchase Request Created", requestInfo);

                var mail = new MailRequestDto
                {
                    ToEmail = recipientEmail,
                    CcEmails = ccEmail,
                    Subject = subject,
                    BodyHtml = bodyHtml
                };

                _mailService.SendEmailInBackground(mail);
                _logger.LogInformation($"Queued create notification for IPR {requestId} to {recipientEmail}.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error sending create notification for IPR {requestId}");
            }
        }

        public async Task NotifyApprovalDecisionAsync(int requestId)
        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await connection.OpenAsync();

                var requestQuery = "SELECT * FROM V_InternalPurchaseRequests WHERE Id = @Id;";
                var requestInfo = await connection.QueryFirstOrDefaultAsync(requestQuery, new { Id = requestId });

                if (requestInfo == null)
                {
                    _logger.LogWarning($"Request {requestId} not found for approval notification.");
                    return;
                }

                string recipientEmail = null;
                string ccEmail = null;
                string title = "";
                string subject = "";

                int statusId = requestInfo.StatusId;

                if (statusId == 1) // Partially Approved (L1 complete, go to L2)
                {
                    int nextLevel = (requestInfo.CurrentApprovalLevel ?? 1) + 1;
                    var nextApproverId = await connection.QueryFirstOrDefaultAsync<int?>(
                        "SELECT TOP 1 ApproverUserId FROM IPR_ApprovalConfig WHERE ApprovalLevel = @Level AND IsActive = 1 AND IsDeleted = 0",
                        new { Level = nextLevel }
                    );

                    if (nextApproverId.HasValue)
                    {
                        recipientEmail = await GetUserEmailAsync(nextApproverId.Value);
                        ccEmail = await GetUserEmailAsync(requestInfo.CreatedBy);
                        title = $"Internal Purchase Request Pending Level {nextLevel} Approval";
                        subject = $"Action Required: Internal Purchase Request {requestInfo.RequestCode} pending your approval";
                    }
                }
                else if (statusId == 2) // Fully Approved
                {
                    recipientEmail = await GetUserEmailAsync(requestInfo.CreatedBy);
                    title = "Internal Purchase Request Fully Approved";
                    subject = $"Approved: Internal Purchase Request {requestInfo.RequestCode}";
                }
                else if (statusId == 3) // Rejected
                {
                    recipientEmail = await GetUserEmailAsync(requestInfo.CreatedBy);
                    title = "Internal Purchase Request Rejected";
                    subject = $"Rejected: Internal Purchase Request {requestInfo.RequestCode}";
                }
                else
                {
                    return; // Ignore
                }

                if (string.IsNullOrWhiteSpace(recipientEmail))
                {
                    _logger.LogWarning($"Recipient email not resolved for IPR status {statusId} (Request ID: {requestId}).");
                    return;
                }

                var mail = new MailRequestDto
                {
                    ToEmail = recipientEmail,
                    CcEmails = ccEmail,
                    Subject = subject,
                    BodyHtml = BuildApprovalEmailBody(title, requestInfo)
                };

                _mailService.SendEmailInBackground(mail);
                _logger.LogInformation($"Queued decision notification for IPR {requestId} to {recipientEmail}.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error sending approval notification for IPR {requestId}");
            }
        }

        private async Task<string> GetUserEmailAsync(int userId)
        {
            return await _db.Users
                .AsNoTracking()
                .Where(u => u.Id == userId)
                .Select(u => u.UserName)
                .FirstOrDefaultAsync();
        }

        private static string BuildEmailBody(string headerTitle, dynamic request)
        {
            var content = new StringBuilder();

            content.AppendLine($@"
<div style=""font-family:Segoe UI,Arial,sans-serif;margin:0;padding:0;color:#111111;"">
  <div style=""margin:0 0 8px 0;font-size:18px;font-weight:700;"">{HtmlEncoder.Default.Encode(headerTitle)}</div>
  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Request Code:</span> <span style=""font-weight:600;"">{HtmlEncoder.Default.Encode(request.RequestCode ?? "")}</span></div>
  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Requested By:</span> <span style=""font-weight:600;"">{HtmlEncoder.Default.Encode(request.CreatedByUser ?? "")}</span></div>
  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Department:</span> <span style=""font-weight:600;"">{HtmlEncoder.Default.Encode(request.Department ?? "")}</span></div>
  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Amount:</span> <span style=""font-weight:600;"">{request.Amount}</span></div>
  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Supplier Types:</span> <span style=""font-weight:600;"">{HtmlEncoder.Default.Encode(request.SupplierTypes ?? "")}</span></div>
  
  <div style=""height:1px;background:#e5e7eb;margin:12px 0;""></div>
  <div style=""margin:0 0 8px 0;font-size:16px;font-weight:700;"">Description:</div>
  <div style=""padding:8px;background:#f9fafb;border-left:4px solid #3b82f6;border-radius:4px;font-size:14px;color:#374151;"">
    {request.Description}
  </div>
</div>");

            return WrapInStandardLayout(headerTitle, content.ToString());
        }

        private static string BuildApprovalEmailBody(string headerTitle, dynamic request)
        {
            var content = new StringBuilder();

            string decisionColor = request.StatusId == 3 ? "#7f1d1d" : "#065f46";

            content.AppendLine($@"
<div style=""font-family:Segoe UI,Arial,sans-serif;margin:0;padding:0;color:#111111;"">
  <div style=""margin:0 0 8px 0;font-size:18px;font-weight:700;color:{decisionColor};"">{HtmlEncoder.Default.Encode(headerTitle)}</div>
  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Request Code:</span> <span style=""font-weight:600;"">{HtmlEncoder.Default.Encode(request.RequestCode ?? "")}</span></div>
  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Requested By:</span> <span style=""font-weight:600;"">{HtmlEncoder.Default.Encode(request.CreatedByUser ?? "")}</span></div>
  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Current Status:</span> <span style=""font-weight:600;color:{decisionColor}"">{HtmlEncoder.Default.Encode(request.StatusName ?? "")}</span></div>
  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Amount:</span> <span style=""font-weight:600;"">{request.Amount}</span></div>
  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Supplier Types:</span> <span style=""font-weight:600;"">{HtmlEncoder.Default.Encode(request.SupplierTypes ?? "")}</span></div>
  
  <div style=""height:1px;background:#e5e7eb;margin:12px 0;""></div>
  <div style=""margin:0 0 8px 0;font-size:16px;font-weight:700;"">Description:</div>
  <div style=""padding:8px;background:#f9fafb;border-left:4px solid #3b82f6;border-radius:4px;font-size:14px;color:#374151;"">
    {request.Description}
  </div>");

            if (request.StatusId == 3 && !string.IsNullOrWhiteSpace(request.RejectionRemark))
            {
                content.AppendLine($@"
  <div style=""margin-top:12px;margin-bottom:8px;font-size:16px;font-weight:700;color:#7f1d1d;"">Rejection Remark:</div>
  <div style=""padding:8px;background:#fef2f2;border-left:4px solid #ef4444;border-radius:4px;font-size:14px;color:#991b1b;"">
    {HtmlEncoder.Default.Encode(request.RejectionRemark)}
  </div>");
            }

            content.AppendLine("</div>");

            return WrapInStandardLayout(headerTitle, content.ToString());
        }

        private static string WrapInStandardLayout(string title, string content)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html>")
              .AppendLine("<html lang=\"en\">")
              .AppendLine("<head>")
              .AppendLine("  <meta charset=\"utf-8\">")
              .AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">")
              .AppendLine($"  <title>{HtmlEncoder.Default.Encode(title)}</title>")
              .AppendLine("</head>")
              .AppendLine("<body style=\"margin:0;padding:0;background:#f6f7f9;\">")
              .AppendLine($@"
                <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""border-collapse:collapse;background:#000000;"">
                  <tr>
                    <td align=""center"" style=""padding:14px 8px;"">
                      <span style=""font-family:Segoe UI,Arial,sans-serif;font-size:24px;line-height:28px;font-weight:700;color:#ffffff;"">
                        Haier AMS Portal
                      </span>
                    </td>
                  </tr>
                </table>")
              .AppendLine($@"
                <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""border-collapse:collapse;background:#f6f7f9;"">
                  <tr>
                    <td align=""center"" style=""padding:16px;"">
                      <table role=""presentation"" width=""720"" cellspacing=""0"" cellpadding=""0"" border=""0"" 
                             style=""width:100%;max-width:720px;border-collapse:collapse;background:#ffffff;border:1px solid #e5e7eb;border-radius:8px;"">
                        <tr>
                          <td style=""padding:24px;"">
                            {content}
                          </td>
                        </tr>
                      </table>
                    </td>
                  </tr>
                </table>")
              .AppendLine($@"
                <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""border-collapse:collapse;background:#e5e5e5;"">
                  <tr>
                    <td align=""center"" style=""padding:12px 8px;"">
                      <span style=""font-family:Segoe UI,Arial,sans-serif;font-size:18px;line-height:22px;font-weight:700;color:#333333;"">
                        Haier Asset Management System Portal
                      </span>
                      <div style=""margin-top:8px;font-size:12px;color:#6b7280;"">
                        <strong>Note:- This is an auto-generated mail from the AMS System, please do not reply.</strong>
                      </div>
                    </td>
                  </tr>
                </table>")
              .AppendLine("</body>")
              .AppendLine("</html>");
            return sb.ToString();
        }
    }
}
