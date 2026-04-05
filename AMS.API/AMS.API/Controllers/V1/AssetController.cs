using AMS.Model.Dto.Asset;
using AMS.Model.Dto.Logistics.Disposal;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.Request;
using AMS.Model.Dto.Request.Asset;
using AMS.Service.Helper;
using AMS.Service.IRepository;
using AMS.Service.Repository.Logistics.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{

    public class AssetController(IAssetService asset, IInventoryService inventory, IWebHostEnvironment env) : BaseAPIV1Controller
    {

        private readonly IAssetService _asset = asset;
        private readonly IInventoryService _inventory = inventory;
        private readonly IWebHostEnvironment _env = env;

        #region Asset

        [HttpPost("create-update")]
        public async Task<IActionResult> CreateAssetAsync(AssetMasterDto assetMaster)
        {
            assetMaster.CreatedBy = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            return Ok(await _asset.CreateAssetAsync(assetMaster));
        }


        [HttpGet("assets")]
        public async Task<IActionResult> GetAssetAsync()
        {
            return Ok(await _asset.GetAssetAsync());
        }

        [HttpGet("active-assets")]
        public async Task<IActionResult> GetActiveAssetAsync()
        {
            return Ok(await _asset.GetActiveAssetAsync());
        }

        [HttpGet("asset-by-id/{id}")]
        public async Task<IActionResult> GetAssetInventoryByIdAsync(int id)
        {
            var result = await _inventory.GetAssetInventoryByIdAsync(id);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("{encryptedId}/decrypted")]
        public async Task<IActionResult> GetAssetInventoryByIdAsync(string encryptedId)
        {
            if (string.IsNullOrWhiteSpace(encryptedId))
                return BadRequest("Invalid asset identifier.");

            int assetId;
            try
            {
                string decryptedId = AesEncryption.Decrypt(encryptedId);
                if (!int.TryParse(decryptedId, out assetId))
                    return BadRequest("Decryption failed. Invalid asset ID format.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Decryption error: {ex.Message}");
            }

            var result = await _inventory.GetAssetInventoryByIdAsync(assetId);

            if (result == null)
                return NotFound($"Asset with ID {assetId} not found.");

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("decrypt")]
        public async Task<IActionResult> GetAssetInventoryByIdV1Async(string encryptedData)
        {
            if (string.IsNullOrWhiteSpace(encryptedData))
                return BadRequest(new { message = "Invalid asset identifier." });

            int assetId;
            try
            {
                var decodedData = Uri.UnescapeDataString(encryptedData);
                string decryptedId = AesEncryption.Decrypt(decodedData);

                if (!int.TryParse(decryptedId, out assetId))
                    return BadRequest(new { message = "Decryption failed. Invalid asset ID format." });
            }
            catch (Exception)
            {
                // Optionally log: _logger.LogError(ex, "Decryption error");
                return BadRequest(new { message = "Decryption error. Please verify the URL or contact support." });
            }

            var result = await _inventory.GetAssetInventoryByIdAsync(assetId);

            if (result?.Data == null)
                return NotFound(new { message = $"Asset with ID {assetId} not found." });

            return Ok(result);
        }




        [HttpGet("by-user-context")]
        public async Task<IActionResult> GetAssetByUserContextAsync()
        {

            return Ok(await _asset.GetAssetByUserContextAsync());
        }

        [HttpGet("categories")]
        public async Task<IActionResult> GetAssetCategoryAsync()
        {
            return Ok(await _asset.GetAssetCategoryAsync(User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpPatch("update-status")]
        public async Task<IActionResult> UpdateAssetStatusAsync([FromQuery] int id)
        {
            return Ok(await _asset.UpdateAssetStatusAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpGet("assets/by-brand")]
        public async Task<IActionResult> GetAssetsByBrandAsync([FromQuery] int brandId)
        {
            return Ok(await _asset.GetAssetsByBrandAsync(brandId));
        }
        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteAssetAsync([FromQuery] int id)
        {
            return Ok(await _asset.DeleteAssetAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpGet("excel-export")]
        public async Task<IActionResult> ExcelExportAsync()
        {
            var fileContents = await _asset.ExcelExportAsync();
            var fileName = $"AssetsMaster_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpGet("{ownershipId}/{assetId}/department-asset-code")]
        public async Task<IActionResult> FatchDepartmentAssetCodeAsync(int ownershipId, int assetId)
        {
            if (ownershipId == 0)
            {
                ownershipId = 1;
            }

            return Ok(await _asset.FatchDepartmentAssetCodeAsync(ownershipId, assetId, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpGet("{ownershipId}/{assetId}/sap-code")]
        public async Task<IActionResult> FatchsapCodeAsync(int ownershipId, int assetId)
        {
            if (ownershipId == 0)
            {
                ownershipId = 1;
            }

            return Ok(await _asset.FatchSapCodeAsync(ownershipId, assetId, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [AllowAnonymous]
        [HttpGet("qr-code-by-serial-number/{serialNumber}")]
        public async Task<IActionResult> GenerateAssetQRCodeAsync(string serialNumber)
        {
            string projectRoot = _env.ContentRootPath;
            var referer = Request.Headers.Referer.FirstOrDefault();
            var pdfBytes = await _asset.GenerateAssetQRCodeAsync(serialNumber, referer, projectRoot); // Pass an asset ID if needed
            return File(pdfBytes, "image/png");
        }


        [HttpPost("qr-code-label-data")]
        public async Task<IActionResult> AssetQRCodeDataAsync(AssetQRFilterDataDto asset)
        {
            string projectRoot = _env.ContentRootPath;
            var referer = Request.Headers.Referer.FirstOrDefault();
            return Ok(await _asset.GetAssetQRLabelDataAsync(asset, referer, projectRoot));
        }






        #endregion

        #region asset-description
        [HttpPost("description/create-update")]
        public async Task<IActionResult> CreateAssetDescriptionAsync(AssetDescriptionReqDto assetMaster)
        {
            assetMaster.CreatedBy = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            return Ok(await _asset.CreateAssetDescriptionAsync(assetMaster));
        }


        [HttpGet("descriptions")]
        public async Task<IActionResult> GetAssetDescriptionAsync()
        {
            return Ok(await _asset.GetAssetDescriptionAsync());
        }

        [HttpPatch("description/update-status")]
        public async Task<IActionResult> UpdateAssetDescriptionStatusAsync([FromQuery] int id)
        {
            return Ok(await _asset.UpdateAssetDescriptionStatusAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpDelete("description/delete")]
        public async Task<IActionResult> DeleteAssetDescriptionAsync([FromQuery] int id)
        {
            return Ok(await _asset.DeleteAssetDescriptionAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }


        #endregion

        #region asset-category

        [HttpGet("category")]
        public async Task<IActionResult> GetAssetCategorisAsync()
        {
            return Ok(await _asset.GetAssetDescriptionAsync());
        }

        [HttpGet("assets-category-master")]
        public async Task<IActionResult> GetAssetsCategoryMasterAsync()
        {
            return Ok(await _asset.GetAssetsCategoryMasterAsync());
        }
        #endregion

        #region asset-configuration


        #endregion

        [HttpGet("export")]
        public async Task<IActionResult> ExportAssetReportAsync([FromQuery] AssetFilterDataDto filter)
        {
            var fileBytes = await _asset.ExportAssetReportAsync(filter);
            var fileName = $"ReportExport_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

    }
}
