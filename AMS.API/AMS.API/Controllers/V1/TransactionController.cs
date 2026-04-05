using AMS.API.Extensions;
using AMS.Model.Dto.Asset;
using AMS.Model.Dto.Logistics.Amortization;
using AMS.Model.Dto.Request;
using AMS.Model.Dto.Request.Accessories;
using AMS.Model.Dto.Request.Asset;
using AMS.Model.Dto.Request.Datacard;
using AMS.Model.Dto.Request.Transfer;
using AMS.Model.Pagging;
using AMS.Service.IRepository;
using AMS.Service.Repository;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.RenderTree;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PuppeteerSharp;
using PuppeteerSharp.Media;
using System.Security.Claims;
using System.Text;
using System.Web;

namespace AMS.API.Controllers.V1
{

    public class TransactionController(ITransactionService assetAllocation, IWebHostEnvironment hostingEnv, ILogger<TransactionController> logger) : BaseAPIV1Controller
    {
        private readonly ITransactionService _transaction = assetAllocation;
        private readonly ILogger<TransactionController> _logger = logger;
        private readonly IWebHostEnvironment _hostingEnv = hostingEnv;


        [HttpPost("user-allocation")]
        public async Task<IActionResult> UserAssetAllocationAsync([FromBody] AssetAllocationRequestDto requestDto)
        {
            requestDto.CreatedBy = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            requestDto.Referer = Request.Headers.Referer.FirstOrDefault();
            return Ok(await _transaction.UserAssetAllocationAsync(requestDto));
        }

        [HttpPost("user-accessory-allocation")]
        public async Task<IActionResult> UserAccessoryAllocationAsync([FromBody] AccessoryAllocationRequestDto requestDto)
        {
            requestDto.CreatedBy = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Ok(await _transaction.UserAccessoryAllocationAsync(requestDto));
        }


        [HttpGet("accessory-allocation/{requestId}")]
        public async Task<IActionResult> GetAllocationDetailsAsync(Guid requestId)
        {
            return Ok(await _transaction.GetAllocationDetailsAsync(requestId));
        }

        [AllowAnonymous]
        [HttpGet("asset-acknowledge-details/{userAssetTransactionId}/{serialNumber}")]
        public async Task<IActionResult> GetAssetAcknowledgeDetails(int userAssetTransactionId, string serialNumber)
        {
            return Ok(await _transaction.GetAssetAcknowledgeDetails(userAssetTransactionId, serialNumber));
        }

        [AllowAnonymous]
        [HttpPost("asset-acknowledgment-submit-status")]
        public async Task<IActionResult> AssetAcknowledgmentSubmitStatusAsync([FromBody] AssetAcknowledgmentStatusRequestDto request)
        {
            return Ok(await _transaction.AssetAcknowledgmentSubmitStatusAsync(request));
        }

        [HttpPost("asset-acknowledgment-submit-status/bulk")]
        public async Task<IActionResult> AssetAcknowledgmentSubmitStatusBulkAsync([FromBody] List<AssetAcknowledgmentStatusRequestDto> request)
        {
            return Ok(await _transaction.AssetAcknowledgmentSubmitStatusBulkAsync(request));
        }


        [HttpGet("acknowledged-assets")]
        public async Task<IActionResult> GetAcknowledgedAssetsAsync([FromQuery] AcknowledgedAssetQueryDto queryDto)
        {
            return Ok(await _transaction.GetAcknowledgedAssetsAsync(queryDto));
        }
        [HttpGet("assets/approver-role")]
        public async Task<IActionResult> GetApproverRoleAsync()
        {
            return Ok(await _transaction.GetApproverRoleAsync());
        }

        [HttpGet("users/{userId}/assets/return-eligible")]
        public async Task<IActionResult> GetUserAssetsEligibleForReturnAsync(int userId)
        {
            return Ok(await _transaction.GetUserAssetsEligibleForReturnAsync(userId));
        }

        [HttpGet("users/{userId}/assets/license-eligible")]
        public async Task<IActionResult> GetUserAssetsEligibleForLicenseAsync(int userId)
        {
            return Ok(await _transaction.GetUserAssetsEligibleForLicenseAsync(userId));
        }

        [HttpGet("users/{userId}/datacard/return-eligible")]
        public async Task<IActionResult> GetUserDatacardEligibleForReturnAsync(int userId)
        {
            return Ok(await _transaction.GetUserDatacardEligibleForReturnAsync(userId));
        }

        [HttpGet("users/{userId}/software/return-eligible")]
        public async Task<IActionResult> GetUserSoftwareEligibleForReturnAsync(int userId)
        {
            return Ok(await _transaction.GetUserSoftwareEligibleForReturnAsync(userId));
        }

        [HttpGet("users/{userId}/software/software-allocate")]
        public async Task<IActionResult> GetUserSoftwareAllocateAsync(int userId)
        {
            return Ok(await _transaction.GetUserSoftwareAllocateAsync(userId));
        }

        [HttpGet("users/{userId}/accessories/return-eligible")]
        public async Task<IActionResult> GetUserAccessoriesEligibleForReturnAsync(int userId)
        {
            return Ok(await _transaction.GetUserAccessoriesEligibleForReturnAsync(userId));
        }

        [HttpPost("return-user-items")]
        public async Task<IActionResult> ReturnUserItemsAsync([FromBody] ReturnRequestDto requestDto)
        {
            requestDto.CreatedBy = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Ok(await _transaction.ReturnUserItemsAsync(requestDto));
        }

        [HttpPost("asset-accessories/transfer")]
        public async Task<IActionResult> AssetAccessoryTransferAsync([FromBody] TransferAssetAccessoryDto requestDto)
        {
            requestDto.CreatedBy = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Ok(await _transaction.AssetAccessoryTransferAsync(requestDto));
        }


        [HttpGet("{inventoryId:int}/history")]
        public async Task<IActionResult> GetHistoryAssetTransactionAsync(int inventoryId)
        {
            return Ok(await _transaction.GetHistoryAssetTransactionAsync(inventoryId));
        }

        [HttpPost("user-datacard-allocation")]
        public async Task<IActionResult> UserDatacardAllocationAsync([FromBody] DatacardAllocationRequestDto requestDto)
        {
            requestDto.CreatedBy = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Ok(await _transaction.UserDatacardAllocationAsync(requestDto));
        }

        //[AllowAnonymous]
        //[HttpGet("po-acknowledge-details/{purchaseOrderNumber}")]
        //public async Task<IActionResult> GetPoAcknowledgeDetails( string purchaseOrderNumber)
        //{
        //    var decodedPONumber = HttpUtility.UrlDecode(purchaseOrderNumber);
        //    return Ok(await _transaction.GetPoAcknowledgeDetails(decodedPONumber));
        //}


        [AllowAnonymous]
        [HttpGet("po-acknowledge-details/{purchaseOrderNumber}")]
        public async Task<IActionResult> DownloadPurchaseOrderPdf(string purchaseOrderNumber)
        {
            // Step 1: Get PO data from API/service
            var decodedPONumber = HttpUtility.UrlDecode(purchaseOrderNumber);
            var poData = await _transaction.GetPoAcknowledgeDetails(decodedPONumber);

            // Step 2: Read HTML template
            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates", "Reports", "po_report.html");
            string htmlTemplate = await System.IO.File.ReadAllTextAsync(templatePath);

            // Step 3: Load Logo
            string logoPath = Path.Combine(_hostingEnv.ContentRootPath, "assets", "media", "haierlogo.jpg");
            string logoBase64 = Convert.ToBase64String(await System.IO.File.ReadAllBytesAsync(logoPath));
            string logoDataUri = $"data:image/jpeg;base64,{logoBase64}";


            var headerHtml = poData.Data.purchaseheader.IsHeader == true
        ? $@"<div class='header'><img src='{logoDataUri}' height='40' style='margin-left:20px;'  /></div>"
        : "<div style='height:100px;'></div>";

            var footerHtml = poData.Data.purchaseheader.IsFooter == true
    ? @$"
    <style>
        .footer-wrapper {{
            font-family: Arial, sans-serif;
            font-size: 12px;
            color: #555;
            width: 100%;
            padding-top: 10px;
            margin-top: 10px;
            text-align: center;
            border-top: 1px solid #ccc;
            height: 80px;
            box-sizing: border-box;
        }}
    </style>
    <div class='footer-wrapper'>
        <b>Haier Appliances (India) Pvt. Limited</b><br />
        CIN: U74140DL2003PTC119101<br />
        Regd. Office: Building No – 1, Okhla Industrial Estate, Phase III, New Delhi-110020<br />
        Corp. & Admin Office: Plot No H-6, DMIC Integrated Industrial Township, Greater Noida, Uttar Pradesh - 201308<br />
        Tel.: 011-39496000, 30674000 | Fax:011-30674088 <br />
        E-mail: info&#64;haierindia.com | Website:www.haier.com/in
    </div>"
    : "<div style='height:100px;'></div>";



            // ✅ Billing Address
            string billingHtml = "";
            if (!string.IsNullOrWhiteSpace(poData.Data.purchaseheader.BillingAddress))
            {
                billingHtml = $"<p><strong>Billing Address:</strong><br /> {poData.Data.purchaseheader.BillingAddress}</p>";
            }

            // ✅ Shipping Address
            string shippingHtml = "";
            if (!string.IsNullOrWhiteSpace(poData.Data.purchaseheader.ShippingAddress))
            {
                shippingHtml = $"<p><strong>Shipping Address:</strong><br /> {poData.Data.purchaseheader.ShippingAddress}</p>";
            }

            string oasCodeRow = "";
            if (!string.IsNullOrWhiteSpace(poData.Data.purchaseheader.OASCode))
            {
                oasCodeRow = $"<tr><td><strong>OAS Code:</td><td>{poData.Data.purchaseheader.OASCode}</strong></td></tr>";
            }



            // 3. Terms & Conditions
            string termListHtml = "";
            if (poData.Data.termAndConditions?.Any() == true)
            {
                termListHtml = "<ul>" + string.Join("", poData.Data.termAndConditions
                    .Select(x => $"<li>{x.Descriptions}</li>")) + "</ul>";
            }

            string scopeListHtml = "";
            if (poData.Data.scopeofwork?.Any() == true)
            {
                scopeListHtml = "<div class='scope'>" +
                                    "<strong>Scope of Work:</strong>" +
                                    "<ul>" +
                                        string.Join("", poData.Data.scopeofwork.Select(x => $"<li>{x.ScopeOfWork}</li>")) +
                                    "</ul>" +
                                "</div>";
            }

            string subjectHtml = "";
            if (!string.IsNullOrWhiteSpace(poData.Data.purchaseheader.Reference0))
            {
                subjectHtml = $"<div class='section'><strong>Subject:</strong> {poData.Data.purchaseheader.Reference0}</div>";
            }



            // 5. Replace in HTML
            htmlTemplate = htmlTemplate
                .Replace("{{PONumber}}", poData.Data.purchaseheader.OrderPurchaseCode)
                .Replace("{{PODate}}", poData.Data.purchaseheader.PurchaseOrderDate.ToString("dd-MMM-yyyy"))
                  .Replace("{{OASCodeRow}}", oasCodeRow)
                .Replace("{{VendorName}}", poData.Data.VendorName ?? "")
                .Replace("{{VendorAddress}}", poData.Data.VendorAddress ?? "")
                .Replace("{{VendorEmail}}", poData.Data.VendorEmail ?? "")
                .Replace("{{VendorPerson}}", poData.Data.VendorPerson ?? "")
                .Replace("{{Vendorphone}}", poData.Data.VendorNumber ?? "")
                .Replace("{{Subject}}", poData.Data.purchaseheader.Reference0 ?? "")
                .Replace("{{Ckeditor}}", poData.Data.purchaseheader.CKeditorContent ?? "")
                .Replace("{{Detail}}", poData.Data.purchaseheader.Reference1 ?? "")
                .Replace("{{ShippingAddress}}", shippingHtml ?? "")
                .Replace("{{BillingAddress}}", billingHtml ?? "")
                .Replace("{{TermAndConditions}}", termListHtml ?? "")
                .Replace("{{ScopeOfWork}}", scopeListHtml ?? "");

            var launchOptions = new LaunchOptions
            {
                Headless = true,
                ExecutablePath = @"C:\Program Files\Google\Chrome\Application\chrome.exe",
                Args = new[]
                {
                    "--no-sandbox",
                    "--disable-setuid-sandbox",
                    "--disable-dev-shm-usage",
                    "--disable-gpu"
                }
            };

            using var browser = await Puppeteer.LaunchAsync(launchOptions);
            using var page = await browser.NewPageAsync();
            await page.SetContentAsync(htmlTemplate);

            var pdfBytes = await page.PdfDataAsync(new PdfOptions
            {
                Format = PaperFormat.A4,
                PrintBackground = true,
                DisplayHeaderFooter = true,
                MarginOptions = new MarginOptions
                {
                    Top = "100px",
                    Bottom = "120px"   // ✅ Make this >= footer height
                },
                HeaderTemplate = headerHtml,
                FooterTemplate = footerHtml
            });


            return File(pdfBytes, "application/pdf", $"PurchaseOrder_{purchaseOrderNumber}.pdf");

            //var pdfBytes = await page.PdfDataAsync(new PdfOptions
            //{
            //    Format = PaperFormat.A4,
            //    PrintBackground = true,
            //    DisplayHeaderFooter = true,
            //    MarginOptions = new MarginOptions { Top = "100px", Bottom = "100px" },
            //    HeaderTemplate = $@"
            //<style>
            //    .header {{
            //        font-size: 12px;
            //        text-align: left;
            //        padding-left: 30px;
            //        font-family: Arial;
            //    }}
            //</style>
            //<div class='header'>
            //    <img src='{logoDataUri}' height='40'/>
            //</div>",
            //    FooterTemplate = @"
            //<style>
            //    .footer {
            //        font-size: 10px;
            //        text-align: center;
            //        color: #555;
            //        font-family: Arial;
            //    }
            //</style>
            //<div class='footer'>
            //    Haier Appliances (India) Pvt. Limited<br>
            //    CIN: U74140DL2003PTC119101, Website: www.haier.com/in
            //</div>"
            //});

            //return File(pdfBytes, "application/pdf", $"PurchaseOrder_{orderId}.pdf");
        }


        [HttpGet("accessory-transactions/paged")]
        public async Task<IActionResult> RetrievePaginatedAccessoryTransactionsAsync([FromQuery] AccessoryTransactionParams param)
        {
            var inventories = await _transaction.RetrievePaginatedAccessoryTransactionsAsync(param);
            Response.AddPaginationHeader(inventories.CurrentPage, inventories.PageSize, inventories.TotalCount, inventories.TotalPages);
            return Ok(inventories);
        }


        [HttpGet("accessory-transactions/excel-export")]
        public async Task<IActionResult> ExportAccessoryTransactionsExcel([FromQuery] AccessoryTransactionParams param)
        {
            var fileContents = await _transaction.ExportAccessoryTransactionsExcelAsync(param);
            var fileName = $"AccessoryTransactions{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }





    }
}
