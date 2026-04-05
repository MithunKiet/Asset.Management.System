using AMS.API.Extensions;
using AMS.Model.Dto.GatePassDto;
using AMS.Model.Dto.Logistics.Disposal;
using AMS.Model.Pagging;
using AMS.Service.IRepository;
using AMS.Service.Repository.Logistics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PuppeteerSharp;
using PuppeteerSharp.Media;
using System.Security.Claims;
using System.Text;

namespace AMS.API.Controllers.V1
{
    public class GatePassController(IGatePassService gatePassService,ILogger<GatePassController> logger) : BaseAPIV1Controller
    {
         private readonly IGatePassService _gatePassService =gatePassService;
         private readonly ILogger<GatePassController> _logger = logger;


        [HttpPost("create-update")]
        public async Task<IActionResult> CreateGatePassAsync([FromBody] GatePassInventoryDto gatePassInventoryDto)
        {
            return Ok(await _gatePassService.CreateGatePassAsync(gatePassInventoryDto, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        //[HttpDelete("delete")]
        //public async Task<IActionResult> DeleteGatePassAsync([FromQuery] int id)
        //{
        //    return Ok(await _gatePassService.DeleteGatePassAsync(id));
        //}

        [HttpGet("list-by-user-pagination")]
        public async Task<IActionResult> GetGatePassListByUser([FromQuery] GatePassListParam gatepassParams)
        {
            var gatepassview = await _gatePassService.GetGatePassListByUserAsync(gatepassParams,User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            Response.AddPaginationHeader(gatepassview.CurrentPage, gatepassview.PageSize, gatepassview.TotalCount, gatepassview.TotalPages);
            return Ok(gatepassview);
        }

        [HttpGet("asset/list")]
        public async Task<IActionResult> FetchAssetApprovalListAsync([FromQuery] GatePassFilterDto filter)
             => Ok(await _gatePassService.FetchAssetApprovalListAsync(filter));

        [HttpPost("approve")]
        public async Task<IActionResult> ApproveGatePass([FromBody] ApproveGatePassRequest request)
        {
            if (request == null)
                return BadRequest("Invalid request");

            var result = await _gatePassService.ApproveGatePassAsync(request, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            return Ok(result.Message);
        }

        [AllowAnonymous]
        [HttpGet("pdf/{gatePassNumber}")]
        public async Task<IActionResult> GenerateGatePassPdf(string gatePassNumber)
        {
            var model = await _gatePassService.GetGatePassPdfFromSP(gatePassNumber);

            if (model == null)
                return NotFound("Invalid gate pass number");

            string templatePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "EmailTemplates", "Reports", "GatePassPdf.html"
            );

            string html = await System.IO.File.ReadAllTextAsync(templatePath);
            int assetCount = model.Assets?.Count ?? 0;
            html = html.Replace("{{AssetCount}}", assetCount.ToString());
            html = html.Replace("{{GatePassNumber}}", model.GatePassNumber)
                       .Replace("{{CreatedDate}}", model.CreatedDate.ToString("dd-MMM-yyyy"))
                       .Replace("{{CreatedByName}}", model.CreatedByName)
                       .Replace("{{VendorName}}", model.VendorName)
                       .Replace("{{VendorAddress}}", model.VendorAddress)
                       .Replace("{{Purpose}}", model.Purpose)
                       .Replace("{{Through}}", model.Through)
                       .Replace("{{Remark}}", model.Remark)
                       .Replace("{{PickupBy}}", model.PickupBy)
                       .Replace("{{PickupContactNo}}", model.PickupContactNo)
                       .Replace("{{FromlocationName}}", model.FromlocationName)
                       .Replace("{{TolocationName}}", model.TolocationName)
                       .Replace("{{DepartmentName}}", model.DepartmentName)
                       .Replace("{{WorkdayId}}", model.WorkdayId)
                       .Replace("{{EmployeeCode}}", model.EmployeeCode)
                       .Replace("{{Email}}", model.Email)
                       .Replace("{{BranchName}}", model.BranchName)
                       .Replace("{{PersonalPhoneNumber}}", model.PersonalPhoneNumber)
                       .Replace("{{DesignationName}}", model.DesignationName)
                       .Replace("{{ReturnableDate}}",
                                model.ReturnableDate?.ToString("dd-MMM-yyyy") ?? "-");

            // =======================
            // Replace Assets Rows
            // =======================
            var assetRows = string.Join("", model.Assets.Select((x, i) => $@"
        <tr>
            <td>{i + 1}</td>
            <td>{x.AdminAssetCode}</td>
            <td>{x.SerialNumber}</td>
            <td>{x.Model}</td>
            <td>{x.AssetType}</td> 
            <td>{x.OriginalValue}</td>

        </tr>"));

            html = html.Replace("{{AssetsRows}}", assetRows);

            // =======================
            // Replace Approval Rows
            // =======================
            var approvalRows = string.Join("", model.Approvals.Select(a => $@"
        <tr>
            <td>{a.LevelOrder}</td>
            <td>{a.ApproverName}</td>
            <td class='{a.Status.ToLower()}'>{a.Status}</td>
            <td>{a.ActionDate?.ToString("dd-MMM-yyyy HH:mm") ?? "-"}</td>
        </tr>"));

            html = html.Replace("{{ApprovalRows}}", approvalRows);

            // ===========================
            // Launch Local Chrome
            // ===========================
            string chromePath = @"C:\Program Files\Google\Chrome\Application\chrome.exe";

            await using var browser = await Puppeteer.LaunchAsync(new LaunchOptions
            {
                Headless = true,
                ExecutablePath = chromePath,
                Args = new[] { "--no-sandbox", "--disable-gpu" }
            });

            await using var page = await browser.NewPageAsync();
            await page.SetContentAsync(html);

            var pdfBytes = await page.PdfDataAsync(new PdfOptions
            {
                Format = PaperFormat.A4,
                PrintBackground = true,
                DisplayHeaderFooter = true,
                MarginOptions = new MarginOptions
                {
                    Top = "10px",
                    Bottom = "40px",
                    Left = "5px",
                    Right = "5px"
                },

                HeaderTemplate = @"<div style='font-size:8px; color:#999; width:100%; padding-left:20px;'>
                           <!-- empty header -->
                       </div>",

                FooterTemplate = @"
        <div style='font-size:10px; color:#555; width:100%; text-align:center; padding:5px;'>
            Haier Appliances India Pvt Ltd — Gate Pass Generated System
        </div>"
            });

            return File(pdfBytes, "application/pdf", $"GatePass_{model.GatePassNumber}.pdf");
        }




    }
}
