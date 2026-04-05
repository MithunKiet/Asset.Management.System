using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.Logistics.Amortization;
using AMS.Model.Dto.Logistics.Disposal;
using AMS.Model.Dto.Logistics.Transfer;
using AMS.Model.Entities.Logistics.Amortization;
using AMS.Service.IRepository;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;

namespace AMS.Service.Notifications.Logistics
{
    public class AmortizationNotifier(ApplicationDbContext db, IConfiguration config, IdentityContextDto identityContext,
        IMailNotifyService mailService, ILogger<AmortizationNotifier> logger)
    {
        #region Fields & Constructor
        private readonly IConfiguration _config = config ?? throw new ArgumentNullException(nameof(config));
        private readonly ApplicationDbContext _db = db ?? throw new ArgumentNullException(nameof(db));
        private readonly IMailNotifyService _mailService = mailService ?? throw new ArgumentNullException(nameof(mailService));
        private readonly IdentityContextDto _identityContext = identityContext ?? throw new ArgumentNullException(nameof(identityContext));
        private readonly ILogger<AmortizationNotifier> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        #endregion


        #region Private Methods

        private async Task<AssetAmortizationDetailDto> GetAmortizationDetailsAsync(string requestNumber, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(requestNumber))
                throw new ArgumentException("Request number cannot be null or empty.", nameof(requestNumber));

            // Fetch header first
            var header = await _db.V_AssetAmortizationRequestHeaders
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.RequestNumber == requestNumber, cancellationToken)
                .ConfigureAwait(false);

            if (header is null)
                return null;

            // Fetch related details
            var details = await _db.V_AssetAmortizationRequestDetails
                .AsNoTracking()
                .Where(d => d.HeaderId == header.Id)
                .OrderByDescending(d => d.CreatedDate) // optional: consistent ordering
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);


            return new AssetAmortizationDetailDto
            {
                AmortizationHeader = header,
                AmortizationDetail = details,

            };
        }
        private async Task<List<AssetAmortizationRequestDetailView>> FetchAmortizationDetailsAsync(List<int> ids, CancellationToken ct)
        {
            const string sql = @"
                    SELECT Id,HeaderId,IsAmortized,AssetId,Quantity,Asset,AssetCodePrefix,Type,Category,CategoryId,AssetCategoryId,AssetCategory,Remarks,
                            Status,ApprovalStageId,ApprovedBy,ApproverName,ApprovalDate,ApproverRemarks,IsActive,RequestNumber,RequestDate,HeaderStatus,DepartmentId,
                            Department,OrganizationId,Organization,WarehouseId,Warehouse,CreatedBy,WorkdayId,CreatedName,CreatedDate,UpdatedBy,
                            UpdatedDate,IsDeleted,DeletedBy,DeletedDate
                    FROM [V_AssetAmortizationRequestDetails]
                    WHERE Id IN @Ids;";
            return [.. await _db.Database.GetDbConnection()
                .QueryAsync<AssetAmortizationRequestDetailView>(sql, new { Ids = ids })];
        }
        private async Task<string> GetLoggedUserEmailAsync()
        {
            return await _db.V_AspNetUsers
                .Where(x => x.Id == _identityContext.UserId)
                .Select(x => x.OfficialEmail)
                .FirstOrDefaultAsync();
        }
        private async Task<List<string>> GetAmortizationAdminEmailsAsync()
        {
            var emails = await _db.V_AssetDisposalEmailRecipients
                .Where(x => x.IsActive && !x.IsDeleted && x.Role.ToLower() == "admin")
                .Select(x => x.OfficialEmail)
                .ToListAsync();
            return emails;
        }
        private async Task NotifyRequesterAmortizationApprovalAsync(List<AssetAmortizationRequestDetailView> transferList, CancellationToken ct)
        {
            var groupedByWarehouse = transferList
                .Where(x => !string.IsNullOrWhiteSpace(x.Warehouse))
                .GroupBy(x => x.Warehouse);

            foreach (var grp in groupedByWarehouse)
            {
                string warehouseName = grp.Key;
                var warehouseTransfers = grp.ToList();

                var primaryRecipient = await _db.V_AspNetUserRoles
                    .Where(r => r.Warehouse == warehouseName && r.Name.ToUpper() == "BLM")
                    .Select(r => r.OfficialEmail)
                    .FirstOrDefaultAsync(ct);

                var ccEmail = await _db.Users
                    .Where(u => u.Id == _identityContext.UserId)
                    .Select(u => u.OfficialEmail)
                    .FirstOrDefaultAsync(ct);
                if (string.IsNullOrWhiteSpace(primaryRecipient))
                {
                    _logger.LogWarning(
                        "Email skipped: No BLM found for Warehouse={Warehouse}. Records={Count}",
                        warehouseName, warehouseTransfers.Count);
                    continue;
                }
                var ccList = new List<string> { ccEmail };
                var ccProcessedEmails = await LogisticsNotificationUtility.ProcessCCNotificationEmailsAsync((int)grp.First().CreatedBy, ccList, _db);

                var mail = new MailRequestDto
                {
                    ToEmail = primaryRecipient,
                    CcEmails = string.Join(";", ccProcessedEmails),
                    Subject = "Asset Amortization Request Approved",
                    BodyHtml = AmortizationDetaildEmailBody(warehouseTransfers)
                };

                _mailService.SendEmailInBackground(mail);
            }

        }
        private async Task NotifyAssetAmortizationRejectedAsync(List<AssetAmortizationRequestDetailView> amortization, CancellationToken ct)
        {
            var groupedByWarehouse = amortization
                .Where(x => !string.IsNullOrWhiteSpace(x.Warehouse))
                .GroupBy(x => x.Warehouse);

            foreach (var grp in groupedByWarehouse)
            {
                string warehouseName = grp.Key;
                var warehouseAmortization = grp.ToList();

                var primaryRecipient = await _db.V_AspNetUserRoles
                    .Where(r => r.Warehouse == warehouseName && r.Name.ToUpper() == "BLM")
                    .Select(r => r.OfficialEmail)
                    .FirstOrDefaultAsync(ct);

                var ccEmail = await _db.Users
                    .Where(u => u.Id == _identityContext.UserId)
                    .Select(u => u.OfficialEmail)
                    .FirstOrDefaultAsync(ct);
                if (string.IsNullOrWhiteSpace(primaryRecipient))
                {
                    _logger.LogWarning(
                        "Email skipped: No BLM found for Warehouse={Warehouse}. Records={Count}",
                        warehouseName, warehouseAmortization.Count);
                    continue;
                }
                var ccList = new List<string> { ccEmail };
                var ccProcessedEmails = await LogisticsNotificationUtility.ProcessCCNotificationEmailsAsync((int)warehouseAmortization[0].CreatedBy, ccList, _db);

                var mail = new MailRequestDto
                {
                    ToEmail = primaryRecipient,
                    CcEmails = ccEmail,
                    Subject = "Asset Amortization Request Approved",
                    BodyHtml = AmortizationDetaildEmailBody(warehouseAmortization) // ✅ Only warehouse specific
                };

                _mailService.SendEmailInBackground(mail);
            }



        }

        #region Email Body Renderer
        private static string BuildSubmissionAmortizationEmailBody(AssetAmortizationDetailDto assetAmortization)
        {
            ArgumentNullException.ThrowIfNull(assetAmortization);

            var header = assetAmortization.AmortizationHeader;
            var items = assetAmortization.AmortizationDetail ?? [];

            static string Enc(string s) => HtmlEncoder.Default.Encode(s ?? string.Empty);
            static string Dash(string s) => string.IsNullOrWhiteSpace(s) ? "—" : s.Trim();

            // Request Details
            var reqNo = Dash(header.RequestNumber);
            var requestedBy = Dash($"({header.WorkdayId}) {header.CreatedName}");
            var reqDate = header.RequestDate == default
                ? "—"
                : header.RequestDate.ToString("dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture);

            // Build item rows (FIXED for Amortization)
            var rows = new StringBuilder(Math.Max(256, items.Count * 96));
            foreach (var it in items)
            {
                rows.AppendLine($@"
                 <tr>
                    <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Asset)}</td>
                    <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Type)}</td>
                    <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Category)}</td>
                    <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Quantity.ToString())}</td>
                 </tr>");
            }

            // Header Banner
            static string RenderHeaderBanner(string title) => $@"
        <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" 
               style=""border-collapse:collapse;background:#000;"">
            <tr>
                <td align=""center"" style=""padding:14px 8px;"">
                    <span style=""font-family:Segoe UI,Arial,sans-serif;font-size:24px;font-weight:700;color:#fff;"">
                        {HtmlEncoder.Default.Encode(title)}
                    </span>
                </td>
            </tr>
        </table>";

            // Footer banner
            static string RenderFooterBanner(string text) => $@"
        <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" 
               style=""border-collapse:collapse;background:#f3f4f6;"">
            <tr>
                <td align=""center"" style=""padding:12px 8px;"">
                    <span style=""font-family:Segoe UI,Arial,sans-serif;font-size:16px;font-weight:700;color:#333;"">
                        {HtmlEncoder.Default.Encode(text)}
                    </span>
                </td>
            </tr>
        </table>";

            // Notes
            static string RenderNotes() => @"
        <div style=""margin-top:8px;font-size:12px;color:#6b7280;
                     font-family:Segoe UI,Arial,sans-serif;padding:5px"">
            <strong>Note:</strong> This is an auto-generated email from the AMS system. Do not reply.
        </div>";

            // Card wrapper start & end
            const string CardTableStart = @"
        <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" 
               style=""border-collapse:collapse;background:#f6f7f9;"">
          <tr>
            <td align=""center"" style=""padding:16px;"">
              <table role=""presentation"" width=""720"" cellspacing=""0"" cellpadding=""0"" border=""0"" 
                     style=""width:100%;border-collapse:collapse;background:#fff;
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

            // Body content
            var content = new StringBuilder(1024);
            content.AppendLine($@"
        <div style=""font-family:Segoe UI,Arial,sans-serif;font-size:14px;color:#111;"">
            <div style=""font-size:18px;font-weight:700;margin-bottom:8px;"">Asset Amortization Request</div>

            <div style=""margin:4px 0;""><strong>Request No:</strong> {Enc(reqNo)}</div>
            <div style=""margin:4px 0;""><strong>Requested By:</strong> {Enc(requestedBy)}</div>
            <div style=""margin:4px 0;""><strong>Request Date:</strong> {Enc(reqDate)}</div>
            <div style=""margin:4px 0;""><strong>Warehouse:</strong> 
                 {Enc(header.Warehouse)} ({Enc(header.WarehouseCode)})</div>

            <div style=""height:1px;background:#e5e7eb;margin:12px 0;""></div>

            <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0""
                   style=""border-collapse:collapse;width:100%;"">
                <thead>
                    <tr>
                        <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;text-align:left;font-weight:600;"">
                            Asset
                        </th>
                        <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;text-align:left;font-weight:600;"">
                            Type
                        </th>
                        <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;text-align:left;font-weight:600;"">
                            Category
                        </th>
                        <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;text-align:left;font-weight:600;"">
                            Quantity
                        </th>
                    </tr>
                </thead>
                <tbody>
                    {rows}
                </tbody>
            </table>

                </div> <div style=""margin-top:12px;"">
                <strong>Remarks:</strong>
                <div style=""border:1px solid #e5e7eb;padding:8px;border-radius:4px;
                            background:#fafafa;margin-top:4px;font-size:14px;"">
                    " + Enc(Dash(header.Remarks)) + @"
                    </div>
                </div>
            ");

            // Final assemble
            var sb = new StringBuilder(6000);
            sb.AppendLine("<!DOCTYPE html>")
              .AppendLine("<html lang=\"en\">")
              .AppendLine("<head>")
              .AppendLine("  <meta charset=\"utf-8\">")
              .AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">")
              .AppendLine("  <title>Asset Amortization</title>")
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
        private static string AmortizationDetaildEmailBody(IEnumerable<AssetAmortizationRequestDetailView> transferDetails)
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
                    <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.RequestNumber)}</td>
                    <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.RequestDate.ToString("dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture))}</td>
                    <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.IsAmortized == true ? "Yes" : "No")}</td>
                    <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Asset)}</td>
                    <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Type)}</td>
                    <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Category)}</td>
                    <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Quantity.ToString())}</td>
                    <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.ApproverRemarks)}</td>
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
                    <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" 
                           style=""border-collapse:collapse;background:#f3f4f6;"">
                        <tr>
                            <td align=""center"" style=""padding:12px 8px;"">
                                <span style=""font-family:Segoe UI,Arial,sans-serif;font-size:16px;font-weight:700;color:#333;"">
                                    {HtmlEncoder.Default.Encode(text)}
                                </span>
                            </td>
                        </tr>
                    </table>";


            static string RenderNotes() => @"
        <div style=""margin-top:8px;font-size:12px;color:#6b7280;
                    font-family:Segoe UI,Arial,sans-serif;padding:5px"">
          <strong>Note:</strong> This is an auto-generated email from the AMS system, please do not reply.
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
                <div style=""margin:0 0 8px 0;font-size:18px;font-weight:700;"">Asset Amortization Items</div>
                <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""border-collapse:collapse;width:100%;"">
                  <thead>
                    <tr>
                        <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;text-align:left;font-weight:600;"">
                            Request Number
                        </th>
                       
                        <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;text-align:left;font-weight:600;"">
                            Request Date
                        </th>
                        <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;text-align:left;font-weight:600;"">
                            	Is Amortized
                        </th>
                        <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;text-align:left;font-weight:600;"">
                            Asset
                        </th>
                        <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;text-align:left;font-weight:600;"">
                            Type
                        </th>
                        <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;text-align:left;font-weight:600;"">
                            Category
                        </th>
                        <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;text-align:left;font-weight:600;"">
                            Quantity
                        </th>
                        <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;text-align:left;font-weight:600;"">
                            Approver Remarks
                        </th>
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

        #endregion

        #region Public Method
        public async Task NotifyOnSubmissionAsync(string requestNumber)
        {
            var loggedInUserEmail = await GetLoggedUserEmailAsync();
            var adminRecipientEmails = await GetAmortizationAdminEmailsAsync();
            var amortizationDetailDto = await GetAmortizationDetailsAsync(requestNumber);
            var ccList = new List<string> { loggedInUserEmail };
            var ccProcessedEmails = await LogisticsNotificationUtility.ProcessCCNotificationEmailsAsync((int)amortizationDetailDto.AmortizationHeader.CreatedBy, ccList, _db);

            var mail = new MailRequestDto
            {
                ToEmail = string.Join(";", adminRecipientEmails),
                CcEmails = string.Join(";", ccProcessedEmails),
                Subject = $"Amortization Request #{amortizationDetailDto.AmortizationHeader.RequestNumber} Notification",
                BodyHtml = BuildSubmissionAmortizationEmailBody(amortizationDetailDto)
            };
            _mailService.SendEmailInBackground(mail);

        }
        public async Task NotifyAssetAmortizationAfterApprovedAsync(List<int> ids, CancellationToken ct = default)
        {
            if (ids == null || !ids.Any())
                return;

            // ✅ Common DB Fetch Logic
            var transferList = await FetchAmortizationDetailsAsync(ids, ct);
            if (!transferList.Any())
                return;

            await NotifyRequesterAmortizationApprovalAsync(transferList, ct);
        }
        public async Task NotifyAssetAmortizationRejectedAsync(List<int> ids, CancellationToken ct = default)
        {
            if (ids == null || !ids.Any())
                return;

            // ✅ Common DB Fetch Logic
            var transferList = await FetchAmortizationDetailsAsync(ids, ct);
            if (!transferList.Any())
                return;

            await NotifyAssetAmortizationRejectedAsync(transferList, ct);

        }
        #endregion

    }
}
