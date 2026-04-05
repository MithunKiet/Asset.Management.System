using AMS.API.Extensions;
using AMS.Model.Dto.Filter;
using AMS.Model.Dto.Logistics.Amortization;
using AMS.Model.Dto.Request.Asset;
using AMS.Model.Pagging;
using AMS.Service.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{
    [Route("api/v{version:apiVersion}/assets/inventory")]

    public class InventoryController(IInventoryService inventory, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment env) : BaseAPIV1Controller
    {
        private readonly IInventoryService _inventory = inventory;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly IWebHostEnvironment _env = env;

        [AllowAnonymous]
        [HttpPost("filter-and-sort")]
        public IActionResult GetFilteredAndSortedData([FromQuery] GridRequest request)
        {
            return Ok("");
        }

        [HttpPost("create-update")]
        public async Task<IActionResult> CreateAssetInventoryAsync([FromBody] AssetInventoryReqDto assetDto)
        {
            return Ok(await _inventory.CreateAssetInventoryAsync(assetDto, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpGet("export-asset-inventory-template")]
        public async Task<IActionResult> ExportAssetInventoryTemplate()
        {
            var fileContents = await _inventory.ExportAssetInventoryTemplate();
            var fileName = $"AddAssetTemplate{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpPost("validate-and-dump-asset-inventory")]
        public async Task<IActionResult> ValidateAndDumpAssetInventoryFileAsync(IFormFile file)
        {

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            stream.Position = 0;
            return Ok(await _inventory.ValidateAssetExcelAndDumpAsync(stream));
        }

        [HttpGet("import-asset-inventory")]
        public async Task<IActionResult> ImportAssetInventoryAsync([FromQuery] string requestNumber, [FromQuery] bool updateSapAdminCode)
        {
            var importResult = await _inventory.ImportAssetInventoryAsync(requestNumber, updateSapAdminCode, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            return Ok(importResult);
        }

        [HttpGet("asset-inventries")]
        public async Task<IActionResult> GetAssetInventoryAsync()
        {
            return Ok(await _inventory.GetAssetInventoryAsync());
        }

        [HttpGet("paginated")]
        public async Task<IActionResult> RetrievePaginatedBrandsAsync([FromQuery] AssetInventoryParams inventoryParams)
        {
            var inventories = await _inventory.RetrievePaginatedAssetInventoriesAsync(inventoryParams, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            Response.AddPaginationHeader(inventories.CurrentPage, inventories.PageSize, inventories.TotalCount, inventories.TotalPages);
            return Ok(inventories);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteAssetInventoryAsync([FromQuery] int id)
        {
            return Ok(await _inventory.DeleteAssetInventoryAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpPost("{assetId}/upload-oas-file")]
        public async Task<IActionResult> UploadOASFile([FromForm] IFormFile file, int assetId)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }
            var url = _httpContextAccessor.HttpContext.Request.Scheme + "://" + _httpContextAccessor.HttpContext.Request.Host.ToString() + "/";
            return Ok(await _inventory.UploadOASDocsAsync(file, assetId, _env.ContentRootPath, url));
        }

        [HttpGet("excel-export")]
        public async Task<IActionResult> ExcelExportAsync([FromQuery] AssetInventoryParams inventoryParams)
        {
            var fileContents = await _inventory.ExcelExportAsync(inventoryParams);
            var fileName = $"AssetInventory_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpGet("paginated/allocated/{assetId}/{isAssigned}")]
        public async Task<IActionResult> RetrievePaginatedAllocatedAssetInventoriesAsync([FromQuery] AssetInventoryParams inventoryParams, int assetId, bool isAssigned = true)
        {

            var inventories = await _inventory.RetrievePaginatedAllocatedAssetInventoriesAsync(inventoryParams, assetId, isAssigned, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            Response.AddPaginationHeader(inventories.CurrentPage, inventories.PageSize, inventories.TotalCount, inventories.TotalPages);
            return Ok(inventories);
        }

        [HttpGet("assets/purchase-summary")]
        public async Task<IActionResult> GetAssetPurchaseSummaryAsync()
        {
            var inventories = await _inventory.GetAssetPurchaseSummaryAsync(Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
            return Ok(inventories);
        }

        [HttpPost("move-to-inventory")]
        public async Task<IActionResult> MoveAmortizedAssetToInventoryAsync([FromBody] MoveToInventoryDto request)
        {
            var inventories = await _inventory.MoveAmortizedAssetToInventoryAsync(request);
            return Ok(inventories);
        }
       



        #region Asset Configuration

        [HttpGet("validate-asset-serial-number/{serialNumber}")]
        public async Task<IActionResult> ValidateAssetSerialNumberAsync(string serialNumber, CancellationToken cancellationToken)
        {
            return Ok(await _inventory.ValidateAssetSerialNumberAsync(serialNumber, cancellationToken));
        }
        [AllowAnonymous]
        [HttpGet("asset-configuration/{serialNumber}")]
        public async Task<IActionResult> GetAssetConfigurationAsync(string serialNumber)
        {
            return Ok(await _inventory.GetAssetConfigurationAsync(serialNumber));
        }

        [HttpPost("asset-configuration/create-update")]
        public async Task<IActionResult> CreateUpdateAssetConfigurationAsync([FromBody] AssetConfigurationRequestDto configDto)
        {
            return Ok(await _inventory.CreateUpdateAssetConfigurationAsync(configDto, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpGet("asset-configuration/paginated")]
        public async Task<IActionResult> RetrievePaginatedAssetConfigurationsAsync([FromQuery] AssetInventoryParams inventoryParams)
        {
            var inventories = await _inventory.RetrievePaginatedAssetConfigurationsAsync(inventoryParams, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            Response.AddPaginationHeader(inventories.CurrentPage, inventories.PageSize, inventories.TotalCount, inventories.TotalPages);
            return Ok(inventories);
        }

        [HttpGet("export-asset-configuration-template")]
        public async Task<IActionResult> ExportAssetConfigurationTemplate()
        {
            var fileContents = await _inventory.ExportAssetConfigurationTemplate();
            var fileName = $"AssetConfigurationTemplet{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpPost("validate-and-dump-asset-configuration")]
        public async Task<IActionResult> ValidateAndDumpAssetConfigurationFileAsync(IFormFile file)
        {

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            stream.Position = 0; // Reset the stream position
            var importResult = await _inventory.ValidateAssetConfigurationExcelAndDumpAsync(stream, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            return Ok(importResult);
        }

        [HttpGet("import-asset-configuration")]
        public async Task<IActionResult> ImportAssetConfigurationAsync([FromQuery] string requestNumber)
        {
            return Ok(await _inventory.ImportAssetConfigurationAsync(requestNumber, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }
        #endregion

        #region logistics
        /// <summary>
        ///// Search assets by identifiers (Serial No, Model No, SAP Code, Admin Asset Code).
        ///// </summary>

        //[HttpPost("get-assets-by-identifiers")]
        //public async Task<IActionResult> GetAssetsByIdentifiersAsync([FromBody] List<string> assetIdentifiers)
        //{
        //    return Ok(await _inventory.GetAssetsByIdentifiersAsync(assetIdentifiers));
        //}

        [HttpPost("get-eligible-assets-for-repair")]
        public async Task<IActionResult> GetEligibleAssetsForRepairAsync([FromBody] List<string> assetIdentifiers)
        {
            return Ok(await _inventory.GetEligibleAssetsForRepairAsync(assetIdentifiers));
        }
        [HttpPost("get-eligible-assets-for-transfer")]
        public async Task<IActionResult> GetEligibleAssetsForTransferAsync([FromBody] List<string> assetIdentifiers)
        {
            return Ok(await _inventory.GetEligibleAssetsForTransferAsync(assetIdentifiers));
        }
        [HttpPost("get-eligible-assets-for-disposal")]
        public async Task<IActionResult> GetEligibleAssetsForDisposalAsync([FromBody] List<string> assetIdentifiers)
        {
            return Ok(await _inventory.GetEligibleAssetsForDisposalAsync(assetIdentifiers));
        }
        #endregion

    }
}
