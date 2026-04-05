using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.GatePassDto;
using AMS.Service.IRepository;
using AMS.Service.Notifications.Logistics;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Notifications
{
    public class GatePassEmailNotifier(ApplicationDbContext db,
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


        private async Task<string> GetLoggedUserEmailAsync()
        {
            return await _db.V_AspNetUsers
                .Where(x => x.Id == _identityContext.UserId)
                .Select(x => x.OfficialEmail)
                .FirstOrDefaultAsync();
        }

        private async Task<List<string>> GetGatePassLevel1ApproverEmailsAsync(int gatePassId)
        {
            var emails = await (
                from ap in _db.GatePassApprovals
                join u in _db.V_AspNetUsers
                    on ap.ApproverUserId equals u.Id
                where ap.GatePassId == gatePassId
                      && ap.ApprovalLevelId == 1
                      && ap.Status == "Pending"
                select u.OfficialEmail
            )
            .Distinct()
            .ToListAsync();
            
            return emails;
        }


        private async Task<GatePassDetailsDto> GetGatePassDetailsAsync(int gatePassId)
         {
            var viewData = await _db.VW_GatePassSummary
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.GatePassId == gatePassId);

            if (viewData == null)
                return null;

            var dto = new GatePassDetailsDto
            {
                GatePassId = viewData.GatePassId,
                GatePassNumber = viewData.GatePassNumber,
                Model = viewData.Model,
                PurchaseDate = viewData.PurchaseDate,
                VendorName = viewData.VendorName,
                VendorAddress = viewData.VendorAddress,
                Remark = viewData.Remark,
                Through = viewData.Through,
                Purpose = viewData.Purpose,
                PickupBy = viewData.PickupBy,
                PickupContactNo = viewData.PickupContactNo,
                ReturnableDate = viewData.ReturnableDate,
                CurrentStatus = viewData.CurrentStatus,
                CreatedDate = viewData.CreatedDate,

                // 🔵 JSON parsing (isolated + safe)
                Assets = string.IsNullOrWhiteSpace(viewData.AssetsJson)
                    ? new List<GatePassAssetDto>()
                    : JsonConvert.DeserializeObject<List<GatePassAssetDto>>(viewData.AssetsJson),

                Approvals = string.IsNullOrWhiteSpace(viewData.ApprovalsJson)
                    ? new List<GatePassApprovalDto>()
                    : JsonConvert.DeserializeObject<List<GatePassApprovalDto>>(viewData.ApprovalsJson)
            };

            return dto;
        }



        private string BuildGatePassEmailBody(GatePassDetailsDto dto)
        {
            var assetRows = string.Join("", dto.Assets.Select(a =>
                $@"<tr>
            <td>{a.AdminAssetCode}</td>
            <td>{a.SerialNumber}</td>
            <td>{a.Asset}</td>
            <td>{a.AssetType}</td>
            <td>{a.Model}</td>
            <td>{a.OriginalValue}</td>
        </tr>"
            ));

            return $@"
<h3 style='font-family:Segoe UI, Arial, sans-serif; margin-bottom:10px;'>
    Gate Pass Details
</h3>

<table style='
    width:100%;
    border-collapse:collapse;
    font-family:Segoe UI, Arial, sans-serif;
    font-size:14px;
'>
    <tr style='background:#f9fafb;'>
        <td style='padding:10px; border:1px solid #dcdcdc; font-weight:600; width:18%;'>Gate Pass No</td>
        <td style='padding:10px; border:1px solid #dcdcdc; width:32%;'>{dto.GatePassNumber}</td>

        <td style='padding:10px; border:1px solid #dcdcdc; font-weight:600; width:18%;'>Model</td>
        <td style='padding:10px; border:1px solid #dcdcdc; width:32%;'>{dto.Model}</td>
    </tr>

    <tr>
        <td style='padding:10px; border:1px solid #dcdcdc; font-weight:600;'>Company</td>
        <td style='padding:10px; border:1px solid #dcdcdc;'>{dto.VendorName}</td>

        <td style='padding:10px; border:1px solid #dcdcdc; font-weight:600;'>Company Address</td>
        <td style='padding:10px; border:1px solid #dcdcdc;'>{dto.VendorAddress}</td>
    </tr>

    <tr style='background:#f9fafb;'>
        <td style='padding:10px; border:1px solid #dcdcdc; font-weight:600;'>Purpose</td>
        <td style='padding:10px; border:1px solid #dcdcdc;'>{dto.Purpose}</td>

        <td style='padding:10px; border:1px solid #dcdcdc; font-weight:600;'>Remarks</td>
        <td style='padding:10px; border:1px solid #dcdcdc;'>{dto.Remark}</td>
    </tr>

    <tr>
        <td style='padding:10px; border:1px solid #dcdcdc; font-weight:600;'>Pickup Person</td>
        <td style='padding:10px; border:1px solid #dcdcdc;'>{dto.PickupBy}</td>

        <td style='padding:10px; border:1px solid #dcdcdc; font-weight:600;'>Pickup Contact No</td>
        <td style='padding:10px; border:1px solid #dcdcdc;'>{dto.PickupContactNo}</td>
    </tr>

    <tr style='background:#f9fafb;'>
        <td style='padding:10px; border:1px solid #dcdcdc; font-weight:600;'>Returnable Date</td>
        <td style='padding:10px; border:1px solid #dcdcdc;'>
            {dto.ReturnableDate?.ToString("dd-MMM-yyyy") ?? "-"}
        </td>

        <td style='padding:10px; border:1px solid #dcdcdc; font-weight:600;'>Created On</td>
        <td style='padding:10px; border:1px solid #dcdcdc;'>
            {dto.CreatedDate?.ToString("dd-MMM-yyyy")}
        </td>
    </tr>
</table>


<br/>

<table style='border-collapse:collapse; width:100%; font-family:Segoe UI, Arial, sans-serif; font-size:13px;' border='1' cellpadding='6' cellspacing='0'>
    <tr style='background:#f5f5f5; font-weight:600;'>
        <th>Asset Code</th>
        <th>Serial Number</th>
        <th>Asset</th>
        <th>Asset Type</th>
        <th>Model</th>
        <th>Original Value</th>
    </tr>
    {assetRows}
</table>

<br/>
<p>Please login to the system to take action.</p>
";
        }





        public async Task NotifyOnSubmissionAsync(int gatePassId)
        {
            var loggedInUserEmail = await GetLoggedUserEmailAsync();
            var adminRecipientEmails = await GetGatePassLevel1ApproverEmailsAsync(gatePassId);
            var GatePassDetailDto = await GetGatePassDetailsAsync(gatePassId);
            var mail = new MailRequestDto
            {
                ToEmail = string.Join(";", adminRecipientEmails),
                CcEmails = loggedInUserEmail,
                Subject = $"Gate Pass Request #{GatePassDetailDto.GatePassNumber} Notification",
                BodyHtml = BuildGatePassEmailBody(GatePassDetailDto)
            };
            _mailService.SendEmailInBackground(mail);

        }
    }
}
