using AMS.API.Extensions;
using AMS.Model.Dto.Request.Accessories;
using AMS.Model.Pagging;
using AMS.Service.IRepository;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Playwright;
using PuppeteerSharp;
using PuppeteerSharp.Media;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{

    public class AccessoriesController(IAccessoryService accessoryService, ILogger<UserController> logger,
        IHttpContextAccessor httpAccessor, IWebHostEnvironment hostingEnv) : BaseAPIV1Controller
    {
        private readonly IAccessoryService _accessoryService = accessoryService;
        private readonly ILogger<UserController> _logger = logger;
        private readonly IHttpContextAccessor _httpAccessor = httpAccessor;
        private readonly IWebHostEnvironment _hostingEnv = hostingEnv;
        #region Accessories




        [AllowAnonymous]
        [HttpGet("download")]
        public async Task<IActionResult> GeneratePdfAsync()
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = true
            });

            var page = await browser.NewPageAsync();

            // Option 1: Load from URL
            // await page.GotoAsync("https://your-angular-report");

            // Option 2: Load raw HTML
            string html = System.IO.File.ReadAllText("Templates/report.html");
            await page.SetContentAsync(html);

            // Generate PDF
            var pdfBytes = await page.PdfAsync(new PagePdfOptions
            {
                Format = "A4",
                DisplayHeaderFooter = true,
                HeaderTemplate = "<div style='font-size:10px; margin-left:10px;'>Haier Report Header</div>",
                FooterTemplate = "<div style='font-size:10px; text-align:center;'>Page <span class='pageNumber'></span> of <span class='totalPages'></span></div>",
                Margin = new Margin
                {
                    Top = "60px",
                    Bottom = "60px",
                    Left = "20px",
                    Right = "20px"
                },
                PrintBackground = true
            });

            return File(pdfBytes, "application/pdf", "Haier-Report.pdf");
        }
         

        [HttpPost("create")]
        public async Task<IActionResult> CreateAsync(AccessoryMasterReqDto accessory)
        {
            accessory.CreatedBy = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            return Ok(await _accessoryService.CreateAsync(accessory));
        }


        [HttpGet("paginated")]
        public async Task<IActionResult> RetrievePaginatedAccessoryAsync([FromQuery] AccessoryMasterParam accessoryParams)
        {
            var inventories = await _accessoryService.RetrievePaginatedAccessoryAsync(accessoryParams, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            Response.AddPaginationHeader(inventories.CurrentPage, inventories.PageSize, inventories.TotalCount, inventories.TotalPages);
            return Ok(inventories);
        }

        [HttpGet("active-accessories")]
        public async Task<IActionResult> GetActiveAccessoriesAsync()
        {
            return Ok(await _accessoryService.GetActiveAccessoriesAsync(User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpGet("available-stock")]
        public async Task<IActionResult> GetAvailableStockAsync()
        {
            return Ok(await _accessoryService.GetAvailableStockAsync());
        }
        [HttpGet("requestable")]
        public async Task<IActionResult> GetRequestableAccessoriesAsync()
        {
            return Ok(await _accessoryService.GetRequestableAccessoriesAsync());
        }
        #endregion


        #region Inventory

        [HttpPost("inventory")]
        public async Task<IActionResult> CreateInventoryAsync(AccessoryHeaderReq requestDto)
        {
            requestDto.CreatedBy = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            return Ok(await _accessoryService.CreateInventoryAsync(requestDto));
        }

    
        [HttpGet("inventory/paginated")]
        public async Task<IActionResult> RetrievePaginatedAccessoryInventoryAsync([FromQuery] AccessoryHeaderParam accessoryParams)
        {
            var inventories = await _accessoryService.RetrievePaginatedAccessoryInventoryAsync(accessoryParams, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            Response.AddPaginationHeader(inventories.CurrentPage, inventories.PageSize, inventories.TotalCount, inventories.TotalPages);
            return Ok(inventories);
        }

        [HttpGet("inventory/{inventoryId}")]
        public async Task<IActionResult> GetAccessoryInventoryAsync(int inventoryId)
        {
            return Ok(await _accessoryService.GetAccessoryInventoryAsync(inventoryId));

        }


        [HttpPost("inventory/{inventoryId}/upload-accessory-file")]
        public async Task<IActionResult> UploadAccessoryInventoryDocsAsync([FromForm] IFormFile file, int inventoryId)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }
            var url = _httpAccessor.HttpContext.Request.Scheme + "://" + _httpAccessor.HttpContext.Request.Host.ToString() + "/";
            return Ok(await _accessoryService.UploadAccessoryInventoryDocsAsync(file, inventoryId, _hostingEnv.ContentRootPath, url));
        }

        [HttpGet("inventory-detail-extend/paginated")]
        public async Task<IActionResult> RetrievePaginatedAccessoryInventoryAsync([FromQuery] AccessoryDetailExtendedParam accessoryParams)
        {
            var inventories = await _accessoryService.RetrievePaginatedAccessoryInventoryDetailExtendedAsync(accessoryParams, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            Response.AddPaginationHeader(inventories.CurrentPage, inventories.PageSize, inventories.TotalCount, inventories.TotalPages);
            return Ok(inventories);
        }

        [HttpGet("excel-export")]
        public async Task<IActionResult> ExcelExportAsync([FromQuery] AccessoryDetailExtendedParam inventoryParams)
        {
            var fileContents = await _accessoryService.ExcelExportAsync(inventoryParams, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var fileName = $"accessory_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);

        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteAccessoryInventoryAsync([FromQuery] int id)
        {
            return Ok(await _accessoryService.DeleteAccessoryInventoryAsync(id));
        }
      
        [HttpGet("export-accessories-inventory-template")]
        public async Task<IActionResult> ExportAccessoryInventoryTemplate()
        {
            var fileContents = await _accessoryService.ExportAccessoryInventoryTemplate();
            var fileName = $"AddAssetTemplate{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpPost("validate-and-dump-accessory-inventory")]
        public async Task<IActionResult> ValidateAndDumpAssetInventoryFileAsync(IFormFile file)
        {

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            stream.Position = 0; // Reset the stream position
            // Call the service method
            var importResult = await _accessoryService.ValidateAccessoryExcelAndDumpAsync(stream, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            return Ok(importResult);
        }
        
        [HttpGet("import-accessories")]
        public async Task<IActionResult> ImportAccessoriesAsync([FromQuery] string requestNumber)
        {
            return Ok(await _accessoryService.ImportAccessoriesAsync(requestNumber));
        }
        #endregion


        #region inventory for Allocation



        [HttpGet("available-for-allocation")]
        public async Task<IActionResult> GetAvailableAccessories()
        {
            var response = await _accessoryService.GetAvailableAccessoriesForAllocationAsync(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            return Ok(response);
        }
        #endregion



        #region inventory reports
        [HttpGet("department-wise-summary")]
        public async Task<IActionResult> GetSummary()
        {
            var fileContents = await _accessoryService.GetAllocatedAccessorySummaryReport();
            var fileName = $"AllocatedAccessorySummary{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
        #endregion

        [HttpGet("update-requestable-status")]
        public async Task<IActionResult> UpdateAccessoryRequestableStatus([FromQuery] int id)
        {
            return Ok(await _accessoryService.UpdateAccessoryRequestableStatusAsync(id));
        }

    }
}
