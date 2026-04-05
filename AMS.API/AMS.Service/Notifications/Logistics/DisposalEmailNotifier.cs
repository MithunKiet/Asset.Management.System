using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.Logistics.Disposal;
using AMS.Model.Dto.Logistics.Transfer;
using AMS.Service.IRepository;
using AMS.Service.Repository;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace AMS.Service.Notifications.Logistics
{
    public class DisposalEmailNotifier(
        ApplicationDbContext db,
        IConfiguration config,
        IdentityContextDto identityContext,
        IMailNotifyService mailService,
        ILogger<DisposalEmailNotifier> logger)
    {
        #region Fields & Constructor
        private readonly IConfiguration _config = config ?? throw new ArgumentNullException(nameof(config));
        private readonly ApplicationDbContext _db = db ?? throw new ArgumentNullException(nameof(db));
        private readonly IMailNotifyService _mailService = mailService ?? throw new ArgumentNullException(nameof(mailService));
        private readonly IdentityContextDto _identityContext = identityContext ?? throw new ArgumentNullException(nameof(identityContext));
        private readonly ILogger<DisposalEmailNotifier> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        #endregion

        #region Private Methods
        private async Task<AssetDisposalDetailDto> GetDisposalDetailsAsync(string requestNumber, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(requestNumber))
                throw new ArgumentException("Request number cannot be null or empty.", nameof(requestNumber));

            // Fetch header first
            var header = await _db.V_AssetDisposalRequestHeaders
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.RequestNumber == requestNumber, cancellationToken)
                .ConfigureAwait(false);

            if (header is null)
                return null;

            // Fetch related details
            var details = await _db.V_AssetDisposalRequestDetails
                .AsNoTracking()
                .Where(d => d.HeaderId == header.Id)
                .OrderByDescending(d => d.CreatedDate) // optional: consistent ordering
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);
            var disposalDocs = await _db.AssetDisposalDocuments
             .AsNoTracking()
             .Where(d => d.HeaderId == header.Id)
             .OrderByDescending(d => d.CreatedDate) // optional: consistent ordering
             .ToListAsync(cancellationToken)
             .ConfigureAwait(false);
            var quotationDocs = await _db.AssetDisposalQuotationDocuments
            .AsNoTracking()
            .Where(d => d.HeaderId == header.Id)
            .OrderByDescending(d => d.CreatedDate) // optional: consistent ordering
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

            return new AssetDisposalDetailDto
            {
                AssetDisposalHeader = header,
                AssetDisposalDetails = details,
                DisposalDocument = disposalDocs,
                QuotationDocument = quotationDocs
            };
        }
        private async Task<AssetDisposalDetailDto> GetDisposalDetailsAsync(string requestNumber, List<AssetDisposalItemMetaData> disposalItemMetaDataList, CancellationToken cancellationToken = default)
        {
            var detailIds = disposalItemMetaDataList.Select(a => (long)a.Id).ToList();

            if (string.IsNullOrWhiteSpace(requestNumber))
                throw new ArgumentException("Request number cannot be null or empty.", nameof(requestNumber));

            // Fetch header first
            var header = await _db.V_AssetDisposalRequestHeaders
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.RequestNumber == requestNumber, cancellationToken)
                .ConfigureAwait(false);

            if (header is null)
                return null;

            // Fetch related details
            var details = await _db.V_AssetDisposalRequestDetails
                .AsNoTracking()
                .Where(d => d.HeaderId == header.Id && detailIds.Contains(d.Id))
                .OrderByDescending(d => d.CreatedDate) // optional: consistent ordering
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            var disposalDocs = await _db.AssetDisposalDocuments
             .AsNoTracking()
             .Where(d => d.HeaderId == header.Id)
             .OrderByDescending(d => d.CreatedDate) // optional: consistent ordering
             .ToListAsync(cancellationToken)
             .ConfigureAwait(false);
            var quotationDocs = await _db.AssetDisposalQuotationDocuments
            .AsNoTracking()
            .Where(d => d.HeaderId == header.Id)
            .OrderByDescending(d => d.CreatedDate) // optional: consistent ordering
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

            return new AssetDisposalDetailDto
            {
                AssetDisposalHeader = header,
                AssetDisposalDetails = details,
                DisposalDocument = disposalDocs,
                QuotationDocument = quotationDocs
            };
        }
        private async Task<AssetDisposalDetailDto> GetDisposalDetailsAsync(List<DisposalItemsDataDto> disposalItemMetaDataList, CancellationToken cancellationToken = default)
        {
            if (disposalItemMetaDataList == null || disposalItemMetaDataList.Count == 0)
            {
                _logger.LogWarning("GetDisposalDetailsAsync called with empty or null list.");
                return new AssetDisposalDetailDto();
            }

            var detailIds = disposalItemMetaDataList
                .Where(a => a.Id > 0)
                .Select(a => (long)a.Id)
                .Distinct()
                .ToList();

            if (detailIds.Count == 0)
            {
                _logger.LogWarning("No valid detail IDs found in GetDisposalDetailsAsync.");
                return new AssetDisposalDetailDto();
            }

            // ✅ Fetch related details
            var details = await _db.V_AssetDisposalRequestDetails
                .AsNoTracking()
                .Where(d => detailIds.Contains(d.Id))
                .OrderByDescending(d => d.CreatedDate)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            if (details.Count == 0)
            {
                _logger.LogInformation("No disposal details found for IDs: {Ids}", string.Join(",", detailIds));
                return new AssetDisposalDetailDto();
            }

            // ✅ Extract header IDs from fetched details
            var headerIds = details
                .Where(a => a.HeaderId > 0)
                .Select(a => a.HeaderId)
                .Distinct()
                .ToList();

            if (headerIds.Count == 0)
            {
                _logger.LogWarning("No valid header IDs found from disposal details.");
                return new AssetDisposalDetailDto { AssetDisposalDetails = details };
            }

            // ✅ Fetch the most recent header
            var header = await _db.V_AssetDisposalRequestHeaders
                .AsNoTracking()
                .Where(h => headerIds.Contains(h.Id))
                .OrderByDescending(h => h.CreatedDate)
                .FirstOrDefaultAsync(cancellationToken)
                .ConfigureAwait(false);

            if (header == null)
            {
                _logger.LogWarning("No matching header found for disposal details.");
                return new AssetDisposalDetailDto { AssetDisposalDetails = details };
            }

            // ✅ Return assembled DTO
            return new AssetDisposalDetailDto
            {
                AssetDisposalHeader = header,
                AssetDisposalDetails = details
            };
        }




        private async Task<string> GetRequesterEmailAsync(int userId)
        {
            var requesterEmail = await _db.V_AspNetUsers
                .AsNoTracking()
                .Where(u => u.Id == userId)
                .Select(u => u.OfficialEmail)
                .FirstOrDefaultAsync();

            return requesterEmail;
        }
        private async Task<string> GetLoggedUserEmailAsync()
        {
            return await _db.V_AspNetUsers
                .Where(x => x.Id == _identityContext.UserId)
                .Select(x => x.OfficialEmail)
                .FirstOrDefaultAsync();
        }
        private async Task<List<string>> GetDisposalAdminEmailsAsync()
        {
            var emails = await _db.V_AssetDisposalEmailRecipients
                .Where(x => x.IsActive && !x.IsDeleted && x.Role.ToLower() == "admin")
                .Select(x => x.OfficialEmail)
                .ToListAsync();
            return emails;
        }
        private async Task<List<string>> GetHRAdminEmailsAsync()
        {
            var emails = await _db.V_AssetDisposalEmailRecipients
                .Where(x => x.IsActive && !x.IsDeleted && x.Role.ToLower() == "hradmin")
                .Select(x => x.OfficialEmail)
                .ToListAsync();
            return emails;
        }
        private static string BuildDisposalEmailBody(AssetDisposalDetailDto assetDisposal)
        {
            ArgumentNullException.ThrowIfNull(assetDisposal);

            var header = assetDisposal.AssetDisposalHeader;
            var items = assetDisposal.AssetDisposalDetails ?? [];

            static string Enc(string s) => HtmlEncoder.Default.Encode(s ?? string.Empty);
            static string Dash(string s) => string.IsNullOrWhiteSpace(s) ? "—" : s.Trim();

            // Request Details
            var reqNo = Dash(header.RequestNumber);
            var requestedBy = Dash($"({header.WorkdayId}) {header.CreatedName}");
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
          <strong>Important:</strong> Whenever a Asset Disposal request is raised for an asset, 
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
                  <div style=""margin:0 0 8px 0;font-size:18px;font-weight:700;"">Asset Disposal Request</div>
                  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Request No:</span> 
                      <span style=""font-weight:600;"">{Enc(reqNo)}</span></div>
                  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Requested By:</span> 
                      <span style=""font-weight:600;"">{Enc(requestedBy)}</span></div>
                  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Request Date:</span> 
                      <span style=""font-weight:600;"">{Enc(reqDate)}</span></div>
                  <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Warehouse(Code):</span> 
                      <span style=""font-weight:600;"">{Enc(header.Warehouse)}({Enc(header.WarehouseCode)})</span></div>");

            if (rows.Length > 0)
            {
                // Add table header with alignment fix
                content.AppendLine(@"
                <div style=""height:1px;background:#e5e7eb;margin:12px 0;""></div>
                <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""border-collapse:collapse;width:100%;"">
                  <thead>
                    <tr>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Asset</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Serial No</th>
                      <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Model</th>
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
        private static string BuildDisposalApprovalEmailBody(AssetDisposalDetailDto assetDisposal, string action)
        {
            ArgumentNullException.ThrowIfNull(assetDisposal);

            var header = assetDisposal.AssetDisposalHeader;
            var items = assetDisposal.AssetDisposalDetails ?? [];

            static string Enc(string s) => HtmlEncoder.Default.Encode(s ?? string.Empty);
            static string Dash(string s) => string.IsNullOrWhiteSpace(s) ? "—" : s.Trim();

            // Action-based heading and theme
            var isApproved = action.Equals("Approve", StringComparison.OrdinalIgnoreCase);
            var actionColor = isApproved ? "#16a34a" : "#dc2626"; // green for approved, red for rejected
            var actionText = isApproved ? "Approved" : "Rejected";

            // Request Details
            var reqNo = Dash(header.RequestNumber);
            var requestedBy = Dash($"({header.WorkdayId}) {header.CreatedName}");
            var reqDate = header.RequestDate == default
                ? "—"
                : header.RequestDate.ToString("dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture);

            // Build item rows
            var rows = new StringBuilder(Math.Max(256, items.Count * 96));
            foreach (var it in items)
            {
                rows.AppendLine($@"
        <tr>
          <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Asset)}</td>
          <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.SerialNumber)}</td>
          <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Model)}</td>
          <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Remarks)}</td>
        </tr>");
            }

            // Header banner (common)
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
          <strong>Important:</strong> When a disposal request is raised, 
          its status updates automatically based on workflow actions.
        </div>";

            // Table wrappers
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

            // Content body
            var content = new StringBuilder(1024);
            content.AppendLine($@"
          <div style=""font-family:Segoe UI,Arial,sans-serif;margin:0;padding:0;color:#111111;"">
          <div style=""margin-bottom:8px;font-size:18px;font-weight:700;color:{actionColor};"">
              Asset Disposal Request {actionText}
          </div>
          <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Request No:</span> 
              <span style=""font-weight:600;"">{Enc(reqNo)}</span></div>
          <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Requested By:</span> 
              <span style=""font-weight:600;"">{Enc(requestedBy)}</span></div>
          <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Request Date:</span> 
              <span style=""font-weight:600;"">{Enc(reqDate)}</span></div>
          <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Warehouse(Code):</span> 
              <span style=""font-weight:600;"">{Enc(header.Warehouse)} ({Enc(header.WarehouseCode)})</span></div>");

            if (rows.Length > 0)
            {
                content.AppendLine(@"
        <div style=""height:1px;background:#e5e7eb;margin:12px 0;""></div>
        <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""border-collapse:collapse;width:100%;"">
          <thead>
            <tr>
              <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Asset</th>
              <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Serial No</th>
              <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Model</th>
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

            // Final assembly
            var sb = new StringBuilder(6000);
            sb.AppendLine("<!DOCTYPE html>")
              .AppendLine("<html lang=\"en\">")
              .AppendLine("<head>")
              .AppendLine("  <meta charset=\"utf-8\">")
              .AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">")
              .AppendLine($"  <title>Asset Disposal {actionText}</title>")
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
        private static string BuildDisposalUploadQuatationEmailBody(AssetDisposalDetailDto assetDisposal)
        {
            ArgumentNullException.ThrowIfNull(assetDisposal);

            var header = assetDisposal.AssetDisposalHeader;
            var items = assetDisposal.AssetDisposalDetails ?? [];

            static string Enc(string s) => HtmlEncoder.Default.Encode(s ?? string.Empty);
            static string Dash(string s) => string.IsNullOrWhiteSpace(s) ? "—" : s.Trim();

            // Request Details
            var reqNo = Dash(header.RequestNumber);
            var requestedBy = Dash($"({header.WorkdayId}) {header.CreatedName}");
            var reqDate = header.RequestDate == default
                ? "—"
                : header.RequestDate.ToString("dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture);

            // Build Asset Item Rows
            var rows = new StringBuilder(Math.Max(256, items.Count * 96));
            foreach (var it in items)
            {
                rows.AppendLine($@"
        <tr>
          <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Asset)}</td>
          <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.SerialNumber)}</td>
          <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Model)}</td>
          <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Remarks)}</td>
        </tr>");
            }

            // Header banner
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

            // Footer banner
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

            // Footer notes
            static string RenderNotes() => @"
    <div style=""margin-top:8px;font-size:12px;color:#6b7280;
                font-family:Segoe UI,Arial,sans-serif;padding:5px"">
      <strong>Note:</strong> This is an auto-generated email from the AMS system, please do not reply.
    </div>
    <div style=""margin-top:4px;font-size:12px;color:#6b7280;
                font-family:Segoe UI,Arial,sans-serif;padding:5px"">
      <strong>Important:</strong> Disposal requests automatically update their workflow status based on system actions.
    </div>";

            // Card layout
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

            // Body
            var content = new StringBuilder(1024);
            content.AppendLine($@"
      <div style=""font-family:Segoe UI,Arial,sans-serif;margin:0;padding:0;color:#111111;"">
        <div style=""margin-bottom:8px;font-size:18px;font-weight:700;"">
            Asset Disposal Request Details
        </div>
        <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Request No:</span> 
            <span style=""font-weight:600;"">{Enc(reqNo)}</span></div>
        <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Requested By:</span> 
            <span style=""font-weight:600;"">{Enc(requestedBy)}</span></div>
        <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Request Date:</span> 
            <span style=""font-weight:600;"">{Enc(reqDate)}</span></div>
        <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Warehouse(Code):</span> 
            <span style=""font-weight:600;"">{Enc(header.Warehouse)} ({Enc(header.WarehouseCode)})</span></div>");

            if (rows.Length > 0)
            {
                content.AppendLine(@"
        <div style=""height:1px;background:#e5e7eb;margin:12px 0;""></div>
        <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""border-collapse:collapse;width:100%;"">
          <thead>
            <tr>
              <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Asset</th>
              <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Serial No</th>
              <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Model</th>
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

            // Final assembly
            var sb = new StringBuilder(6000);
            sb.AppendLine("<!DOCTYPE html>")
              .AppendLine("<html lang=\"en\">")
              .AppendLine("<head>")
              .AppendLine("  <meta charset=\"utf-8\">")
              .AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">")
              .AppendLine("  <title>Asset Disposal Details</title>")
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
        private static string BuildDisposalOASCodeUpdatedEmailBody(AssetDisposalDetailDto assetDisposal)
        {
            ArgumentNullException.ThrowIfNull(assetDisposal);

            var header = assetDisposal.AssetDisposalHeader;
            var items = assetDisposal.AssetDisposalDetails ?? [];

            static string Enc(string s) => HtmlEncoder.Default.Encode(s ?? string.Empty);
            static string Dash(string s) => string.IsNullOrWhiteSpace(s) ? "—" : s.Trim();

            // Request Details
            var reqNo = Dash(header.RequestNumber);
            var requestedBy = Dash($"({header.WorkdayId}) {header.CreatedName}");
            var reqDate = header.RequestDate == default
                ? "—"
                : header.RequestDate.ToString("dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture);

            // Build Asset Item Rows
            var rows = new StringBuilder(Math.Max(256, items.Count * 96));
            foreach (var it in items)
            {
                rows.AppendLine($@"
        <tr>
          <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(header.OASCode)}</td>
          <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Asset)}</td>
          <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.SerialNumber)}</td>
          <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Model)}</td>
          <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Remarks)}</td>
        </tr>");
            }

            // Header banner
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

            // Footer banner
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

            // Footer notes
            static string RenderNotes() => @"
    <div style=""margin-top:8px;font-size:12px;color:#6b7280;
                font-family:Segoe UI,Arial,sans-serif;padding:5px"">
      <strong>Note:</strong> This is an auto-generated email from the AMS system, please do not reply.
    </div>
    <div style=""margin-top:4px;font-size:12px;color:#6b7280;
                font-family:Segoe UI,Arial,sans-serif;padding:5px"">
      <strong>Important:</strong> Disposal requests automatically update their workflow status based on system actions.
    </div>";

            // Card layout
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

            // Body
            var content = new StringBuilder(1024);
            content.AppendLine($@"
      <div style=""font-family:Segoe UI,Arial,sans-serif;margin:0;padding:0;color:#111111;"">
        <div style=""margin-bottom:8px;font-size:18px;font-weight:700;"">
            Asset Disposal Request Details
        </div>
        <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Request No:</span> 
            <span style=""font-weight:600;"">{Enc(reqNo)}</span></div>
        <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Requested By:</span> 
            <span style=""font-weight:600;"">{Enc(requestedBy)}</span></div>
        <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Request Date:</span> 
            <span style=""font-weight:600;"">{Enc(reqDate)}</span></div>
        <div style=""margin:4px 0;""><span style=""color:#6b7280;"">Warehouse(Code):</span> 
            <span style=""font-weight:600;"">{Enc(header.Warehouse)} ({Enc(header.WarehouseCode)})</span></div>");

            if (rows.Length > 0)
            {
                content.AppendLine(@"
        <div style=""height:1px;background:#e5e7eb;margin:12px 0;""></div>
        <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" border=""0"" style=""border-collapse:collapse;width:100%;"">
          <thead>
            <tr>
              <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">OAS Code</th>
              <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Asset</th>
              <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Serial No</th>
              <th style=""border:1px solid #e5e7eb;background:#f3f4f6;padding:6px;font-weight:600;text-align:left;"">Model</th>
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

            // Final assembly
            var sb = new StringBuilder(6000);
            sb.AppendLine("<!DOCTYPE html>")
              .AppendLine("<html lang=\"en\">")
              .AppendLine("<head>")
              .AppendLine("  <meta charset=\"utf-8\">")
              .AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">")
              .AppendLine("  <title>Asset Disposal Details</title>")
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
        private static string BuildFinalDisposalEmailBody(AssetDisposalDetailDto assetDisposal)
        {
            ArgumentNullException.ThrowIfNull(assetDisposal);

            var header = assetDisposal.AssetDisposalHeader;
            var details = assetDisposal.AssetDisposalDetails ?? [];

            static string Enc(string s) => HtmlEncoder.Default.Encode(s ?? string.Empty);
            static string Dash(string s) => string.IsNullOrWhiteSpace(s) ? "—" : s.Trim();

            var combinedRequests = string.Join(", ", details
                .Select(d => d.RequestNumber)
                .Where(r => !string.IsNullOrWhiteSpace(r))
                .Distinct());

            var reqNo = Dash(combinedRequests);
            var requestedBy = Dash($"({header.WorkdayId}) {header.CreatedName}");
            var reqDate = header.RequestDate == default
                ? "—"
                : header.RequestDate.ToString("dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture);

            // Asset Item Rows
            var rows = string.Join(Environment.NewLine, details.Select(it => $@"
        <tr>
            <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(header.OASCode)}</td>
            <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Asset)}</td>
            <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.SerialNumber)}</td>
            <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Model)}</td>
            <td style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">{Enc(it.Remarks)}</td>
        </tr>"));

            // Header and Footer
            string HeaderBanner(string title) => $@"
        <table width=""100%"" style=""background:#000;padding:14px 8px;"">
            <tr><td align=""center""><span style=""font-size:24px;font-weight:700;color:#fff;"">{Enc(title)}</span></td></tr>
        </table>";

            string FooterBanner(string text) => $@"
        <table width=""100%"" style=""background:#e5e5e5;padding:12px 8px;"">
            <tr><td align=""center""><span style=""font-size:18px;font-weight:700;color:#333;"">{Enc(text)}</span></td></tr>
        </table>";

            const string Notes = @"
        <div style=""margin-top:8px;font-size:12px;color:#6b7280;font-family:Segoe UI,Arial,sans-serif;padding:5px"">
            <strong>Note:</strong> This is an auto-generated email from the AMS system, please do not reply.
        </div>
        <div style=""margin-top:4px;font-size:12px;color:#6b7280;font-family:Segoe UI,Arial,sans-serif;padding:5px"">
            <strong>Important:</strong> Disposal requests automatically update their workflow status based on system actions.
        </div>";

            // Build email body
            var body = $@"
<!DOCTYPE html>
<html lang=""en"">
<head>
    <meta charset=""utf-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1"">
    <title>Final Disposal Notification</title>
</head>
<body style=""margin:0;padding:0;background:#f6f7f9;font-family:Segoe UI,Arial,sans-serif;"">
    {HeaderBanner("Haier AMS Portal")}
    <table width=""100%"" style=""background:#f6f7f9;padding:16px;"">
        <tr><td align=""center"">
            <table width=""720"" style=""background:#fff;border:1px solid #e5e7eb;border-radius:8px;padding:16px;"">
                <tr><td>
                    <div style=""font-size:18px;font-weight:700;margin-bottom:8px;"">Asset Disposal Request Details</div>
                    <div><span style=""color:#6b7280;"">Request No:</span> <strong>{Enc(reqNo)}</strong></div>
                    <div><span style=""color:#6b7280;"">Requested By:</span> <strong>{Enc(requestedBy)}</strong></div>
                    <div><span style=""color:#6b7280;"">Request Date:</span> <strong>{Enc(reqDate)}</strong></div>
                    <div><span style=""color:#6b7280;"">Warehouse(Code):</span> <strong>{Enc(header.Warehouse)} ({Enc(header.WarehouseCode)})</strong></div>
                    {(string.IsNullOrEmpty(rows) ? "" : $@"
                    <hr style=""border:none;height:1px;background:#e5e7eb;margin:12px 0;"">
                    <table width=""100%"" style=""border-collapse:collapse;"">
                        <thead>
                            <tr style=""background:#f3f4f6;"">
                                <th style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">OAS Code</th>
                                <th style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">Asset</th>
                                <th style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">Serial No</th>
                                <th style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">Model</th>
                                <th style=""border:1px solid #e5e7eb;padding:6px;text-align:left;"">Remarks</th>
                            </tr>
                        </thead>
                        <tbody>{rows}</tbody>
                    </table>")}
                </td></tr>
            </table>
        </td></tr>
    </table>
    {FooterBanner("Haier Asset Management System Portal")}
    {Notes}
</body>
</html>";

            return body;
        }


        #endregion

        public async Task NotifyOnSubmissionAsync(string requestNumber)
        {
            var loggedInUserEmail = await GetLoggedUserEmailAsync();
            var adminRecipientEmails = await GetDisposalAdminEmailsAsync();
            var disposalDetailDto = await GetDisposalDetailsAsync(requestNumber);
            var ccList = new List<string> { loggedInUserEmail };
            var ccProcessedEmails = await LogisticsNotificationUtility.ProcessCCNotificationEmailsAsync((int)disposalDetailDto.AssetDisposalHeader.CreatedBy.Value, ccList, _db);

            var mail = new MailRequestDto
            {
                ToEmail = string.Join(";", adminRecipientEmails),
                //CcEmails = loggedInUserEmail,
                CcEmails = string.Join(";", ccProcessedEmails),
                Subject = $"Disposal Request #{disposalDetailDto.AssetDisposalHeader.RequestNumber} Notification",
                BodyHtml = BuildDisposalEmailBody(disposalDetailDto)
            };
            _mailService.SendEmailInBackground(mail);

        }
        public async Task NotifyDisposalUploadQuatationAsync(List<AssetDisposalItemMetaData> disposalItemMetaDataList)
        {
            var detailIds = disposalItemMetaDataList.Select(a => (long)a.Id).ToList();

            var disposalRequestNumbers = await _db.V_AssetDisposalRequestDetails
                .Where(x => detailIds.Contains(x.Id)).Select(o => o.RequestNumber)
                .Distinct()
                .ToListAsync();

            foreach (var requestNumber in disposalRequestNumbers)
            {
                var disposalRequestDto = await GetDisposalDetailsAsync(requestNumber, disposalItemMetaDataList);
                var loggedInUserEmail = await GetLoggedUserEmailAsync();
                var adminRecipientEmails = await GetDisposalAdminEmailsAsync();
                var actionText = "Quotation Uploaded";

                var ccList = new List<string> { loggedInUserEmail };
                 
                var ccProcessedEmails = await LogisticsNotificationUtility.ProcessCCNotificationEmailsAsync((int)disposalRequestDto.AssetDisposalHeader.CreatedBy.Value, ccList, _db);

                var mail = new MailRequestDto
                {
                    ToEmail = string.Join(";", adminRecipientEmails),
                    CcEmails = string.Join(";", ccProcessedEmails),
                    Subject = $"Disposal Request #{disposalRequestDto.AssetDisposalHeader.RequestNumber} {actionText}",
                    BodyHtml = BuildDisposalUploadQuatationEmailBody(disposalRequestDto)
                };

                _mailService.SendEmailInBackground(mail);
            }
        }
        public async Task NotifyDisposalApprovalAsync(List<AssetDisposalItemMetaData> disposalItemMetaDataList, string approvalAction)
        {
            var detailIds = disposalItemMetaDataList.Select(a => (long)a.Id).ToList();

            var disposalRequestNumbers = await _db.V_AssetDisposalRequestDetails
                .Where(x => detailIds.Contains(x.Id)).Select(o => o.RequestNumber)
                .Distinct()
                .ToListAsync();

            foreach (var requestNumber in disposalRequestNumbers)
            {
                var disposalRequestDto = await GetDisposalDetailsAsync(requestNumber, disposalItemMetaDataList);
                var loggedInUserEmail = await GetLoggedUserEmailAsync();
                var adminRecipientEmails = await GetDisposalAdminEmailsAsync();
                var toRecipient = await GetRequesterEmailAsync((int)disposalRequestDto.AssetDisposalHeader.CreatedBy);

                // ✅ Subject changes based on action
                var actionText = approvalAction.Equals("Approve", StringComparison.OrdinalIgnoreCase)
                    ? "Approved"
                    : approvalAction.Equals("Reject", StringComparison.OrdinalIgnoreCase)
                        ? "Rejected"
                        : "Updated";
                var ccList = new List<string> ();
                ccList.AddRange(adminRecipientEmails);
                var ccProcessedEmails = await LogisticsNotificationUtility.ProcessCCNotificationEmailsAsync((int)disposalRequestDto.AssetDisposalHeader.CreatedBy.Value, ccList, _db);

                var mail = new MailRequestDto
                {
                    ToEmail = toRecipient,
                    CcEmails = string.Join(";", ccProcessedEmails),
                    Subject = $"Disposal Request #{disposalRequestDto.AssetDisposalHeader.RequestNumber} {actionText}",
                    BodyHtml = BuildDisposalApprovalEmailBody(disposalRequestDto, approvalAction)
                };

                _mailService.SendEmailInBackground(mail);
            }
        }
        public async Task NotifyOASUpdateAsync(List<AssetDisposalItemMetaData> disposalItemMetaDataList)
        {

            var detailIds = disposalItemMetaDataList.Select(a => (long)a.Id).ToList();

            var disposalRequestNumbers = await _db.V_AssetDisposalRequestDetails
                .Where(x => detailIds.Contains(x.Id)).Select(o => o.RequestNumber)
                .Distinct()
                .ToListAsync();
            foreach (var requestNumber in disposalRequestNumbers)
            {
                var disposalRequestDto = await GetDisposalDetailsAsync(requestNumber, disposalItemMetaDataList);
                var loggedInUserEmail = await GetLoggedUserEmailAsync();
                var adminRecipientEmails = await GetDisposalAdminEmailsAsync();
                var toRecipient = await GetRequesterEmailAsync((int)disposalRequestDto.AssetDisposalHeader.CreatedBy);

                // ✅ Subject changes based on action
                var actionText = "OAS Updated";

                var mail = new MailRequestDto
                {
                    ToEmail = toRecipient,
                    CcEmails = string.Join(";", adminRecipientEmails),
                    Subject = $"Disposal Request #{disposalRequestDto.AssetDisposalHeader.RequestNumber} {actionText}",
                    BodyHtml = BuildDisposalOASCodeUpdatedEmailBody(disposalRequestDto)
                };

                _mailService.SendEmailInBackground(mail);
            }



            
        }
        public async Task NotifyFinalDisposalAsync(List<DisposalItemsDataDto> disposalItemMetaDataList)
        {
            if (disposalItemMetaDataList == null || disposalItemMetaDataList.Count == 0)
                throw new ArgumentException("No disposal items provided.", nameof(disposalItemMetaDataList));

            // Extract distinct IDs
            var detailIds = disposalItemMetaDataList
                .Select(a => (long)a.Id)
                .Distinct()
                .ToList();

            // Fetch Disposal Details
            var disposalRequestDto = await GetDisposalDetailsAsync(disposalItemMetaDataList);
            if (disposalRequestDto?.AssetDisposalDetails == null || !disposalRequestDto.AssetDisposalDetails.Any())
                return;

            var disposalRequestNumbers = disposalRequestDto.AssetDisposalDetails
                .Select(o => o.RequestNumber)
                .Where(r => !string.IsNullOrWhiteSpace(r))
                .Distinct()
                .ToList();

            if (disposalRequestNumbers.Count == 0)
                return;

            // Prepare recipients
            var hrAdminRecipientEmails = await GetHRAdminEmailsAsync();
            var loggedInUserEmail = await GetLoggedUserEmailAsync();
            var adminRecipientEmails = await GetDisposalAdminEmailsAsync();

            var combinedRequests = string.Join(", ", disposalRequestNumbers);

            // Construct mail
            var mail = new MailRequestDto
            {
                ToEmail = string.Join(";", hrAdminRecipientEmails),
                CcEmails = string.Join(";", new[] { loggedInUserEmail }
                                        .Concat(adminRecipientEmails)
                                        .Where(e => !string.IsNullOrWhiteSpace(e))),
                Subject = $"Final Disposal Request #{combinedRequests}",
                BodyHtml = BuildFinalDisposalEmailBody(disposalRequestDto)
            };
            _mailService.SendEmailInBackground(mail);


        }

    }

}




