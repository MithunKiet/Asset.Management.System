using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.Logistics.Transfer;
using AMS.Service.IRepository;
using AMS.Service.Repository;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;

namespace AMS.Service.Notifications.Logistics
{
    public class TransferEmailNotifier(
        ApplicationDbContext db,
        IConfiguration config,
        IdentityContextDto identityContext,
        IMailNotifyService mailService,
        ILogger<TransferEmailNotifier> logger,
        UtilityService utilityService)
    {
        #region Fields & Constructor
        private readonly IConfiguration _config = config ?? throw new ArgumentNullException(nameof(config));
        private readonly ApplicationDbContext _db = db ?? throw new ArgumentNullException(nameof(db));
        private readonly IMailNotifyService _mailService = mailService ?? throw new ArgumentNullException(nameof(mailService));
        private readonly IdentityContextDto _identityContext = identityContext ?? throw new ArgumentNullException(nameof(identityContext));
        private readonly ILogger<TransferEmailNotifier> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        private readonly UtilityService _utilityService = utilityService ?? throw new ArgumentNullException(nameof(utilityService));
        #endregion


        #region Public API
        public async Task SendTransferRequestNotificationAsync(string requestNumber, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(requestNumber))
                throw new ArgumentException("Request number is required.", nameof(requestNumber));

            var transferData = await GetTransferDetailRequestAsync(requestNumber, ct);
            if (transferData is null)
            {
                _logger.LogWarning("Notification not sent: No request found for {RequestNumber}", requestNumber);
                return;
            }

            var recipient = await _db.V_AspNetUserRoles
                .Where(r => r.DepartmentId == _identityContext.DepartmentId && r.Name == "Admin")
                .Select(r => r.OfficialEmail)
                .FirstOrDefaultAsync(ct);

            var ccEmail = await _db.Users
                .AsNoTracking()
                .Where(u => u.Id == _identityContext.UserId)
                .Select(u => u.OfficialEmail)
                .FirstOrDefaultAsync(ct)
                .ConfigureAwait(false);

            var subject = ComposeSubject(transferData.TransferHeader);
            var bodyHtml = TransferEmailBody(transferData);
            var ccList = new List<string> { ccEmail };
            var ccProcessedEmails = await LogisticsNotificationUtility.ProcessCCNotificationEmailsAsync(transferData.TransferHeader.CreatedBy, ccList, _db);

            var mail = new MailRequestDto
            {
                ToEmail = recipient,
                CcEmails = string.Join(";", ccProcessedEmails),
                Subject = subject,
                BodyHtml = bodyHtml
            };

            _mailService.SendEmailInBackground(mail);
            await SendWarehouseTransferNotificationAsync(transferData);
            _logger.LogInformation("Queued Asset Transfer email for {RequestNumber} to {Recipient}.", requestNumber, recipient);
        }
        #endregion

        #region Data Access
        private async Task<TransferAssetDto> GetTransferDetailRequestAsync(string requestNumber, CancellationToken ct = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(requestNumber);

            var queryParams = new DynamicParameters();
            queryParams.Add("@RequestNumber", requestNumber);

            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync(ct);

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetTransferAssetDetailsByRequestNumber",
                queryParams,
                commandType: CommandType.StoredProcedure);

            var header = await multi.ReadFirstOrDefaultAsync<ViewTransferHeadersDto>();
            var items = (await multi.ReadAsync<ViewTransferDetailsDto>()).ToList();

            if (header is null)
            {
                _logger.LogWarning("No Asset Transfer Request found for {RequestNumber}.", requestNumber);
                return null;
            }

            return new TransferAssetDto
            {
                TransferHeader = header,
                TransferDetails = items
            };
        }
        #endregion

        #region Subject Composer
        private static string ComposeSubject(ViewTransferHeadersDto request)
        {
            ArgumentNullException.ThrowIfNull(request);

            string Norm(string s) => string.IsNullOrWhiteSpace(s) ? string.Empty : s.Trim();

            var reqNo = Norm(request.RequestNumber) is { Length: > 0 } ? request.RequestNumber.Trim() : "—";
            var user = Norm(request.RequesterName) ?? "Unknown User";
            var dept = Norm(request.DepartmentName) ?? "Unknown Department";
            var status = Norm(request.Status);

            var subject = $"Asset Transfer Request {reqNo} · {user} · {dept}";
            if (!string.IsNullOrEmpty(status) && !status.Equals("New", StringComparison.OrdinalIgnoreCase))
                subject += $" · {status}";

            return subject;
        }
        #endregion


        #region Email Body Renderer
        private static string TransferEmailBody(TransferAssetDto transferObj)
        {
            ArgumentNullException.ThrowIfNull(transferObj);

            var header = transferObj.TransferHeader;
            var items = transferObj.TransferDetails ?? [];

            static string Enc(string s) => HtmlEncoder.Default.Encode(s ?? string.Empty);
            static string Dash(string s) => string.IsNullOrWhiteSpace(s) ? "—" : s.Trim();

            // Request Details
            var reqNo = Dash(header.RequestNumber);
            var requestedBy = Dash($"({header.RequesterWorkdayId}) {header.RequesterName}");
            var reqDate = header.RequestDate == default
                ? "—"
                : header.RequestDate.ToString("dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture);

            // Build Asset Transfer Item Rows
            var rows = new StringBuilder(Math.Max(256, items.Count * 96));
            foreach (var it in items)
            {
                rows.AppendLine($@"
                <tr>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Asset)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.SerialNumber)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Model)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.FromWarehouseName)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.ToWarehouseName)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Status)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Remarks)}</td>
                </tr>");
            }


            // Reusable Banner Sections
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

            //static string RenderNote() => @"
            //        <div style=""margin-top:8px;font-size:12px;color:#6b7280;font-family:Segoe UI,Arial,sans-serif;padding:5px"">
            //          <strong>Note:</strong> This is an auto-generated email from the AMS system, please do not reply.
            //        </div>";
            static string RenderNotes() => @"
        <div style=""margin-top:8px;font-size:12px;color:#6b7280;
                    font-family:Segoe UI,Arial,sans-serif;padding:5px"">
          <strong>Note:</strong> This is an auto-generated email from the AMS system, please do not reply.
        </div>
        <div style=""margin-top:4px;font-size:12px;color:#6b7280;
                    font-family:Segoe UI,Arial,sans-serif;padding:5px"">
          <strong>Important:</strong> Whenever a Asset Transfer request is raised for an asset, 
          it is automatically marked as <em>Not Working</em> by default.
        </div>";

            // Card Wrappers
            const string CardTableStart = @"
                    <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""border-collapse:collapse;background:#f6f7f9;"">
                      <tr>
                        <td align=""center"" style=""padding:16px;"">
                          <table role=""presentation"" width=""720"" cellspacing=""0"" cellpadding=""0"" border=""0"" 
                                 style=""width:100%;border-collapse:collapse;background:#ffffff;
                                        border:1px solid #e5e7eb;border-radius:8px;"">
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
                  <div style=""margin:0 0 8px 0;font-size:18px;font-weight:700;"">Asset Transfer Request</div>
                  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Request No:</span> 
                      <span style=""font-weight:600;"">{Enc(reqNo)}</span></div>
                  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Requested By:</span> 
                      <span style=""font-weight:600;"">{Enc(requestedBy)}</span></div>
                  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Request Date:</span> 
                      <span style=""font-weight:600;"">{Enc(reqDate)}</span></div>
                  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Department:</span> 
                      <span style=""font-weight:600;"">{Enc(header.DepartmentName)}</span></div>
                  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Organization:</span> 
                      <span style=""font-weight:600;"">{Enc(header.OrganizationName)}</span></div>");

            if (rows.Length > 0)
            {
                // Add table header with alignment fix
                content.AppendLine(@"
                <div style=""height:1px;background:#e5e7eb;margin:12px 0;""></div>
                <div style=""margin:0 0 8px 0;font-size:18px;font-weight:700;"">Asset Transfer Items</div>
                <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""border-collapse:collapse;width:100%;"">
                  <thead>
                    <tr>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Asset</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Serial No</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Model</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">From WH</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">To WH</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Status</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Remarks</th>
                    </tr>
                  </thead>
                  <tbody>");
                content.Append(rows);
                content.AppendLine(@"
                  </tbody>
                </table>");
            }

            content.AppendLine("</div>");

            // Final Assembly
            var sb = new StringBuilder(6000);
            sb.AppendLine("<!DOCTYPE html>")
              .AppendLine("<html lang=\"en\">")
              .AppendLine("<head>")
              .AppendLine("  <meta charset=\"utf-8\">")
              .AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">")
              .AppendLine("  <title>Asset Transfer</title>")
              .AppendLine("</head>")
              .AppendLine("<body style=\"margin:0;padding:0;background:#f6f7f9;\">")
              .AppendLine(RenderHeaderBanner("Haier AMS Portal"))
              .AppendLine(CardTableStart)
              .Append(content)
              .AppendLine(CardTableEnd)
              .AppendLine(RenderFooterBanner("Haier Asset Management System Portal"))
              .AppendLine(RenderNotes())
              .AppendLine("</body>")
              .AppendLine("</html>");

            return sb.ToString();
        }
        private static string TransferDetaildEmailBody(IEnumerable<ViewTransferDetailsDto> transferDetails)
        {
            ArgumentNullException.ThrowIfNull(transferDetails);


            var items = transferDetails ?? [];

            static string Enc(string s) => HtmlEncoder.Default.Encode(s ?? string.Empty);



            // Build Asset Transfer Item Rows
            var rows = new StringBuilder(Math.Max(256, items.Count() * 96));
            foreach (var it in items)
            {
                rows.AppendLine($@"
                <tr>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Asset)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.SerialNumber)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Model)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.FromWarehouseName)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.ToWarehouseName)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Status)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Remarks)}</td>
                </tr>");
            }


            // Reusable Banner Sections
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


            static string RenderNotes() => @"
        <div style=""margin-top:8px;font-size:12px;color:#6b7280;
                    font-family:Segoe UI,Arial,sans-serif;padding:5px"">
          <strong>Note:</strong> This is an auto-generated email from the AMS system, please do not reply.
        </div>
        <div style=""margin-top:4px;font-size:12px;color:#6b7280;
                    font-family:Segoe UI,Arial,sans-serif;padding:5px"">
          <strong>Important:</strong> Whenever a Asset Transfer request is raised for an asset, 
          it is automatically marked as <em>Not Working</em> by default.
        </div>";

            // Card Wrappers
            const string CardTableStart = @"
                    <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""border-collapse:collapse;background:#f6f7f9;"">
                      <tr>
                        <td align=""center"" style=""padding:16px;"">
                          <table role=""presentation"" width=""720"" cellspacing=""0"" cellpadding=""0"" border=""0"" 
                                 style=""width:100%;border-collapse:collapse;background:#ffffff;
                                        border:1px solid #e5e7eb;border-radius:8px;"">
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

            if (rows.Length > 0)
            {
                // Add table header with alignment fix
                content.AppendLine(@"
                <div style=""height:1px;background:#e5e7eb;margin:12px 0;""></div>
                <div style=""margin:0 0 8px 0;font-size:18px;font-weight:700;"">Asset Transfer Items</div>
                <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""border-collapse:collapse;width:100%;"">
                  <thead>
                    <tr>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Asset</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Serial No</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Model</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">From WH</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">To WH</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Status</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Remarks</th>
                    </tr>
                  </thead>
                  <tbody>");
                content.Append(rows);
                content.AppendLine(@"
                  </tbody>
                </table>");
            }

            content.AppendLine("</div>");

            // Final Assembly
            var sb = new StringBuilder(6000);
            sb.AppendLine("<!DOCTYPE html>")
              .AppendLine("<html lang=\"en\">")
              .AppendLine("<head>")
              .AppendLine("  <meta charset=\"utf-8\">")
              .AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">")
              .AppendLine("  <title>Asset Transfer</title>")
              .AppendLine("</head>")
              .AppendLine("<body style=\"margin:0;padding:0;background:#f6f7f9;\">")
              .AppendLine(RenderHeaderBanner("Haier AMS Portal"))
              .AppendLine(CardTableStart)
              .Append(content)
              .AppendLine(CardTableEnd)
              .AppendLine(RenderFooterBanner("Haier Asset Management System Portal"))
              .AppendLine(RenderNotes())
              .AppendLine("</body>")
              .AppendLine("</html>");

            return sb.ToString();
        }
        private static string InTransitTransferDetaildEmailBody(IEnumerable<ViewTransferDetailsDto> transferDetails)
        {
            ArgumentNullException.ThrowIfNull(transferDetails);


            var items = transferDetails ?? [];

            static string Enc(string s) => HtmlEncoder.Default.Encode(s ?? string.Empty);



            // Build Asset Transfer Item Rows
            var rows = new StringBuilder(Math.Max(256, items.Count() * 96));
            foreach (var it in items)
            {
                rows.AppendLine($@"
                <tr>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Asset)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.SerialNumber)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Model)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.FromWarehouseName)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.ToWarehouseName)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.LRNumber)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.LRDate?.ToString("dd-MMM-yyyy") ?? "")}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.InvoiceOrChallanNo)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Status)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Remarks)}</td>
                </tr>");
            }


            // Reusable Banner Sections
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


            static string RenderNotes() => @"
        <div style=""margin-top:8px;font-size:12px;color:#6b7280;
                    font-family:Segoe UI,Arial,sans-serif;padding:5px"">
          <strong>Note:</strong> This is an auto-generated email from the AMS system, please do not reply.
        </div>
        <div style=""margin-top:4px;font-size:12px;color:#6b7280;
                    font-family:Segoe UI,Arial,sans-serif;padding:5px"">
          <strong>Important:</strong> Whenever a Asset Transfer request is raised for an asset, 
          it is automatically marked as <em>Not Working</em> by default.
        </div>";

            // Card Wrappers
            const string CardTableStart = @"
                    <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""border-collapse:collapse;background:#f6f7f9;"">
                      <tr>
                        <td align=""center"" style=""padding:16px;"">
                          <table role=""presentation"" width=""720"" cellspacing=""0"" cellpadding=""0"" border=""0"" 
                                 style=""width:100%;border-collapse:collapse;background:#ffffff;
                                        border:1px solid #e5e7eb;border-radius:8px;"">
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

            if (rows.Length > 0)
            {
                // Add table header with alignment fix
                content.AppendLine(@"
                <div style=""height:1px;background:#e5e7eb;margin:12px 0;""></div>
                <div style=""margin:0 0 8px 0;font-size:18px;font-weight:700;"">Asset Transfer Items</div>
                <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""border-collapse:collapse;width:100%;"">
                  <thead>
                    <tr>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Asset</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Serial No</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Model</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">From WH</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">To WH</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">LRNumber</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">LRDate</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Invoice/ChallanNo</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Status</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Remarks</th>
                    </tr>
                  </thead>
                  <tbody>");
                content.Append(rows);
                content.AppendLine(@"
                  </tbody>
                </table>");
            }

            content.AppendLine("</div>");

            // Final Assembly
            var sb = new StringBuilder(6000);
            sb.AppendLine("<!DOCTYPE html>")
              .AppendLine("<html lang=\"en\">")
              .AppendLine("<head>")
              .AppendLine("  <meta charset=\"utf-8\">")
              .AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">")
              .AppendLine("  <title>Asset Transfer</title>")
              .AppendLine("</head>")
              .AppendLine("<body style=\"margin:0;padding:0;background:#f6f7f9;\">")
              .AppendLine(RenderHeaderBanner("Haier AMS Portal"))
              .AppendLine(CardTableStart)
              .Append(content)
              .AppendLine(CardTableEnd)
              .AppendLine(RenderFooterBanner("Haier Asset Management System Portal"))
              .AppendLine(RenderNotes())
              .AppendLine("</body>")
              .AppendLine("</html>");

            return sb.ToString();
        }
        private static string AcceptanceEmailBody(IEnumerable<ViewTransferDetailsDto> transferDetails)
        {
            ArgumentNullException.ThrowIfNull(transferDetails);


            var items = transferDetails ?? [];

            static string Enc(string s) => HtmlEncoder.Default.Encode(s ?? string.Empty);



            // Build Asset Transfer Item Rows
            var rows = new StringBuilder(Math.Max(256, items.Count() * 96));
            foreach (var it in items)
            {
                rows.AppendLine($@"
                <tr>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Asset)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.SerialNumber)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Model)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.FromWarehouseName)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.ToWarehouseName)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.LRNumber)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.LRDate?.ToString("dd-MMM-yyyy") ?? "")}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.InvoiceOrChallanNo)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Status)}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.AcceptanceDate.Value.ToString("dd-MMM-yyyy") ?? "-")}</td>
                  <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Remarks)}</td>
                </tr>");
            }


            // Reusable Banner Sections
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


            static string RenderNotes() => @"
        <div style=""margin-top:8px;font-size:12px;color:#6b7280;
                    font-family:Segoe UI,Arial,sans-serif;padding:5px"">
          <strong>Note:</strong> This is an auto-generated email from the AMS system, please do not reply.
        </div>
        <div style=""margin-top:4px;font-size:12px;color:#6b7280;
                    font-family:Segoe UI,Arial,sans-serif;padding:5px"">
          <strong>Important:</strong> Whenever a Asset Transfer request is raised for an asset, 
          it is automatically marked as <em>Not Working</em> by default.
        </div>";

            // Card Wrappers
            const string CardTableStart = @"
                    <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""border-collapse:collapse;background:#f6f7f9;"">
                      <tr>
                        <td align=""center"" style=""padding:16px;"">
                          <table role=""presentation"" width=""720"" cellspacing=""0"" cellpadding=""0"" border=""0"" 
                                 style=""width:100%;border-collapse:collapse;background:#ffffff;
                                        border:1px solid #e5e7eb;border-radius:8px;"">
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

            if (rows.Length > 0)
            {
                // Add table header with alignment fix
                content.AppendLine(@"
                <div style=""height:1px;background:#e5e7eb;margin:12px 0;""></div>
                <div style=""margin:0 0 8px 0;font-size:18px;font-weight:700;"">Asset Transfer Items</div>
                <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""border-collapse:collapse;width:100%;"">
                  <thead>
                    <tr>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Asset</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Serial No</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Model</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">From WH</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">To WH</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">LRNumber</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">LRDate</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Invoice/ChallanNo</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Status</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Acceptance Date</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Remarks</th>
                    </tr>
                  </thead>
                  <tbody>");
                content.Append(rows);
                content.AppendLine(@"
                  </tbody>
                </table>");
            }

            content.AppendLine("</div>");

            // Final Assembly
            var sb = new StringBuilder(6000);
            sb.AppendLine("<!DOCTYPE html>")
              .AppendLine("<html lang=\"en\">")
              .AppendLine("<head>")
              .AppendLine("  <meta charset=\"utf-8\">")
              .AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">")
              .AppendLine("  <title>Asset Transfer</title>")
              .AppendLine("</head>")
              .AppendLine("<body style=\"margin:0;padding:0;background:#f6f7f9;\">")
              .AppendLine(RenderHeaderBanner("Haier AMS Portal"))
              .AppendLine(CardTableStart)
              .Append(content)
              .AppendLine(CardTableEnd)
              .AppendLine(RenderFooterBanner("Haier Asset Management System Portal"))
              .AppendLine(RenderNotes())
              .AppendLine("</body>")
              .AppendLine("</html>");

            return sb.ToString();
        }

        #endregion

        #region Notify Warehouse Transfer 
        private async Task SendWarehouseTransferNotificationAsync(TransferAssetDto transferAssetDto, CancellationToken ct = default)
        {
            var originalDetails = transferAssetDto.TransferDetails;

            var groupedByWarehouse = originalDetails
                .Where(x => !string.IsNullOrWhiteSpace(x.ToWarehouseName))
                .GroupBy(x => x.ToWarehouseName);

            foreach (var warehouseGroup in groupedByWarehouse)
            {
                string warehouseName = warehouseGroup.Key;
                var warehouseDetails = warehouseGroup.ToList();

                var primaryRecipientEmail = await _db.V_AspNetUserRoles
                    .Where(r =>
                        r.Warehouse == warehouseName &&
                          r.Name.ToUpper() == "BLM")
                    .Select(r => r.OfficialEmail)
                    .FirstOrDefaultAsync(ct)
                    .ConfigureAwait(false);

                if (string.IsNullOrWhiteSpace(primaryRecipientEmail))
                {
                    _logger.LogWarning(
                         "Email skipped: No BLM found for Warehouse={Warehouse}. Records={Count}",
                         warehouseName, warehouseDetails.Count);
                    continue;
                }

                var ccRecipients = await _db.Users
                    .Where(u => u.Id == _identityContext.UserId)
                    .Select(u => u.OfficialEmail)
                    .FirstOrDefaultAsync(ct)
                    .ConfigureAwait(false);

                transferAssetDto.TransferDetails = warehouseDetails;

                string subject = ComposeSubject(transferAssetDto.TransferHeader);
                string bodyHtml = TransferEmailBody(transferAssetDto);

                var mailRequest = new MailRequestDto
                {
                    ToEmail = primaryRecipientEmail,
                    CcEmails = ccRecipients, // ✅ CC list instead of single string
                    Subject = subject,
                    BodyHtml = bodyHtml
                };

                _mailService.SendEmailInBackground(mailRequest);
            }

            transferAssetDto.TransferDetails = originalDetails;
        }
        #endregion


        #region Asset Transfer After Approved

        public async Task NotifyAssetTransferAfterApprovedAsync(List<int> ids, CancellationToken ct = default)
        {
            if (ids == null || ids.Count == 0)
                return;

            // ✅ Common DB Fetch Logic
            var transferList = await FetchTransferDetailsAsync(ids, ct);
            if (!transferList.Any())
                return;

            await NotifyRequesterAfterApprovalAsync(transferList, ct);
            await NotifyWarehouseAsync(transferList, ct);
        }


        public async Task NotifyAssetTransferRejectedAsync(List<int> ids, CancellationToken ct = default)
        {
            if (ids == null || !ids.Any())
                return;

            // ✅ Common DB Fetch Logic
            var transferList = await FetchTransferDetailsAsync(ids, ct);
            if (!transferList.Any())
                return;

            await SendAssetTransferRejectionEmailAsync(transferList, ct);

        }
        private async Task SendAssetTransferRejectionEmailAsync(List<ViewTransferDetailsDto> transferList, CancellationToken ct)
        {
            var createdByUserId = transferList.First().CreatedBy;

            var recipient = await _db.V_AspNetUserRoles
                .Where(r => r.UserId == createdByUserId)
                .Select(r => r.OfficialEmail)
                .FirstOrDefaultAsync(ct);

            if (string.IsNullOrWhiteSpace(recipient))
                return;

            var ccEmail = await _db.Users
                .Where(u => u.Id == _identityContext.UserId)
                .Select(u => u.OfficialEmail)
                .FirstOrDefaultAsync(ct);

            var mail = new MailRequestDto
            {
                ToEmail = recipient,
                CcEmails = ccEmail,
                Subject = "Asset Transfer Request Rejected",
                BodyHtml = TransferDetaildEmailBody(transferList)
            };

            _mailService.SendEmailInBackground(mail);
        }
        private async Task<List<ViewTransferDetailsDto>> FetchTransferDetailsAsync(List<int> ids, CancellationToken ct)
        {
            const string sql = @"
        SELECT 
            Id, TransferHeaderId, RequestNumber, RequestDate, HeaderStatus, HeaderIsActive,
            DepartmentId, OrganizationId, AssetInventoryId, Asset, Brand, Model,
            AdminAssetCode, DepartmentAssetCode, DepartmentAssetCodeNumeric, SerialNumber,
            FromWarehouseName, ToWarehouseName, LRNumber,LRDate,InvoiceOrChallanNo,
            ApprovedBy, ApproverWorkdayId, ApproverName, ApprovalDate, 
            Remarks, Status,AcceptanceDate,	AcceptanceBy,
            CreatedBy, RequesterWorkdayId, RequesterName
        FROM V_TransferDetails
        WHERE Id IN @Ids;
    ";

            return (await _db.Database.GetDbConnection()
                .QueryAsync<ViewTransferDetailsDto>(sql, new { Ids = ids }))
                .ToList();
        }

        private async Task NotifyRequesterAfterApprovalAsync(List<ViewTransferDetailsDto> transferList, CancellationToken ct)
        {
            var createdByUserId = transferList.First().CreatedBy;

            var recipient = await _db.V_AspNetUserRoles
                .Where(r => r.UserId == createdByUserId)
                .Select(r => r.OfficialEmail)
                .FirstOrDefaultAsync(ct);

            if (string.IsNullOrWhiteSpace(recipient))
                return;

            var ccEmail = await _db.Users
                .Where(u => u.Id == _identityContext.UserId)
                .Select(u => u.OfficialEmail)
                .FirstOrDefaultAsync(ct);
            var ccList = new List<string> { ccEmail };
            var ccProcessedEmails = await LogisticsNotificationUtility.ProcessCCNotificationEmailsAsync(createdByUserId, ccList, _db);

            var mail = new MailRequestDto
            {
                ToEmail = recipient,
                CcEmails = string.Join(";", ccProcessedEmails),
                Subject = "Asset Transfer Request Approved",
                BodyHtml = TransferDetaildEmailBody(transferList)
            };

            _mailService.SendEmailInBackground(mail);
        }


        private async Task NotifyWarehouseAsync(List<ViewTransferDetailsDto> transferList, CancellationToken ct)
        {
            var groupedByWarehouse = transferList
                .Where(x => !string.IsNullOrWhiteSpace(x.ToWarehouseName))
                .GroupBy(x => x.ToWarehouseName);

            foreach (var grp in groupedByWarehouse)
            {
                string warehouseName = grp.Key;
                var warehouseTransfers = grp.ToList();

                var recipient = await _db.V_AspNetUserRoles
                    .Where(r => r.Warehouse == warehouseName && r.Name.ToUpper() == "BLM")
                    .Select(r => new
                    {
                        r.OfficialEmail,
                        r.UserId
                    })
                    .FirstOrDefaultAsync(ct);

                if (string.IsNullOrWhiteSpace(recipient.OfficialEmail))
                {
                    _logger.LogWarning(
                        "Email skipped: No BLM found for Warehouse={Warehouse}. Records={Count}",
                        warehouseName, warehouseTransfers.Count);
                    continue;
                }
                var ccProcessedEmails = await LogisticsNotificationUtility.ProcessCCNotificationEmailsAsync(recipient.UserId, null, _db);

                var mail = new MailRequestDto
                {
                    ToEmail = recipient.OfficialEmail,
                    CcEmails = string.Join(";", ccProcessedEmails),
                    Subject = "Asset Transfer Request Approved",
                    BodyHtml = TransferDetaildEmailBody(warehouseTransfers) // ✅ Only warehouse specific
                };

                _mailService.SendEmailInBackground(mail);
            }
        }
        private async Task NotifyAcceptanceAsync(List<ViewTransferDetailsDto> transferList, CancellationToken ct)
        {
            var createdByUserId = transferList.First().CreatedBy;

            var recipient = await _db.V_AspNetUserRoles
                .Where(r => r.UserId == createdByUserId)
                .Select(r => r.OfficialEmail)
                .FirstOrDefaultAsync(ct);

            if (string.IsNullOrWhiteSpace(recipient))
                return;

            var ccList = new List<string>();

            var ccEmail = await _db.Users
                .Where(u => u.Id == _identityContext.UserId)
                .Select(u => u.OfficialEmail)
                .FirstOrDefaultAsync(ct);
            var adminEmail = await _db.V_AspNetUserRoles
                .Where(r => r.DepartmentId == _identityContext.DepartmentId &&
                            r.Name.ToLower() == "admin")
                .Select(r => r.OfficialEmail)
                .FirstOrDefaultAsync(ct);
            if (!string.IsNullOrWhiteSpace(ccEmail))
                ccList.Add(ccEmail);
            if (!string.IsNullOrWhiteSpace(adminEmail))
                ccList.Add(adminEmail);

            var ccProcessedEmails = await LogisticsNotificationUtility.ProcessCCNotificationEmailsAsync(createdByUserId, ccList, _db);

            var mail = new MailRequestDto
            {
                ToEmail = recipient,
                CcEmails = string.Join(";", ccProcessedEmails), // ✅ Null-safe
                Subject = "Asset Transfer Accepted Successfully",
                BodyHtml = AcceptanceEmailBody(transferList)
            };

            _mailService.SendEmailInBackground(mail);
        }

        #endregion

        #region Asset Transfer In-Transit

        public async Task SendInTransitNotificationsAsync(List<int> ids, CancellationToken ct = default)
        {
            if (ids == null || ids.Count == 0)
                return;

            var transferList = await FetchTransferDetailsAsync(ids, ct);
            if (transferList.Count == 0)
                return;

            await NotifyInTransitWarehouseAsync(transferList, ct);
        }
        private async Task NotifyInTransitWarehouseAsync(List<ViewTransferDetailsDto> transferList, CancellationToken ct)
        {
            var createdByUserId = transferList.First().CreatedBy;



            var ccEmail = await _db.Users
                .Where(u => u.Id == _identityContext.UserId)
                .Select(u => u.OfficialEmail)
                .FirstOrDefaultAsync(ct);

            var groupedByWarehouse = transferList
                .Where(x => !string.IsNullOrWhiteSpace(x.ToWarehouseName))
                .GroupBy(x => x.ToWarehouseName);

            foreach (var grp in groupedByWarehouse)
            {
                string warehouseName = grp.Key;
                var warehouseTransfers = grp.ToList();

                var blmRecipient = await _db.V_AspNetUserRoles
                    .Where(r => r.Warehouse == warehouseName && r.Name.ToUpper() == "BLM")
                    .Select(r => new
                    {
                        r.OfficialEmail,
                        r.UserId
                    })
                    .FirstOrDefaultAsync(ct);

                if (string.IsNullOrWhiteSpace(blmRecipient.OfficialEmail))
                {
                    _logger.LogWarning(
                        "Email skipped: No BLM found for Warehouse={Warehouse}. Records={Count}",
                        warehouseName, warehouseTransfers.Count);
                    continue;
                }

                var ccList = new List<string> { ccEmail };

                var ccProcessedEmails = await LogisticsNotificationUtility.ProcessCCNotificationEmailsAsync(blmRecipient.UserId, ccList, _db);

                var mail = new MailRequestDto
                {
                    ToEmail = blmRecipient.OfficialEmail,
                    CcEmails = string.Join(";", ccProcessedEmails),
                    Subject = "Asset Transfer In-Transit Notification",

                    BodyHtml = InTransitTransferDetaildEmailBody(warehouseTransfers)
                };

                _mailService.SendEmailInBackground(mail);
            }
        }

        #endregion

        #region Asset Transfer Acceptance Notification

        public async Task SendAssetTransferAcceptanceNotificationsAsync(List<int> ids, CancellationToken ct = default)
        {
            if (ids == null || !ids.Any())
                return;

            // ✅ Common DB Fetch Logic
            var transferList = await FetchTransferDetailsAsync(ids, ct);
            if (!transferList.Any())
                return;
            await NotifyAcceptanceAsync(transferList, ct);
        }



        #endregion

    }
}
