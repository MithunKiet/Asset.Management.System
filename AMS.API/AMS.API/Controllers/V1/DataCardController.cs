using AMS.API.Extensions;
using AMS.Model.Dto;
using AMS.Model.Dto.DatacardDto;
using AMS.Model.Dto.Request.Asset;
using AMS.Model.Pagging;
using AMS.Service.Helper;
using AMS.Service.IRepository;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{
    public class DataCardController(IDataCardService datacard) : BaseAPIV1Controller
    {
        private readonly IDataCardService _datacard = datacard;
        
        [HttpPost("create-update")]
        public async Task<IActionResult> CreateDataCardAsync([FromBody] DataCardDto assetDto)
        {
            return Ok(await _datacard.CreateDataCardAsync(assetDto, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpGet("by-user-context")]
        public async Task<IActionResult> GetdatacardByUserContextAsync()
        {
            var contextDto = new IdentityContextDto
            {
                UserId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value),
                OrganizationId = Convert.ToInt32(User.Claims.FirstOrDefault(c => c.Type == "organizationId")?.Value),
                DepartmentId = Convert.ToInt32(User.Claims.FirstOrDefault(c => c.Type == "departmentId")?.Value),
            };
            return Ok(await _datacard.GetdatacardByUserContextAsync(contextDto));
        }

        [HttpGet("paginated")]
        public async Task<IActionResult> RetrievePaginatedBrandsAsync([FromQuery] DatacardInventoryParams inventoryParams)
        {
            try
            {
                var inventories = await _datacard.RetrievePaginateddatacardInverntoriesAsync(inventoryParams, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            Response.AddPaginationHeader(inventories.CurrentPage, inventories.PageSize, inventories.TotalCount, inventories.TotalPages);
            return Ok(inventories);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Server Error: {ex.Message}");
            }
        }

        [HttpGet("{encryptedId}/decrypted")]
        public async Task<IActionResult> GetDatacardByIdAsync(string encryptedId)
        {
            if (string.IsNullOrWhiteSpace(encryptedId))
                return BadRequest("Invalid datacard identifier.");

            int datacardId;
            try
            {
                string decryptedId = AesEncryption.Decrypt(encryptedId);
                if (!int.TryParse(decryptedId, out datacardId))
                    return BadRequest("Decryption failed. Invalid datacard ID format.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Decryption error: {ex.Message}");
            }

            var result = await _datacard.GetdatacardByIdAsync(datacardId);

            if (result == null)
                return NotFound($"Asset with ID {datacardId} not found.");

            return Ok(result);
        }

        [HttpGet("asset-by-id/{id}")]
        public async Task<IActionResult> GetDatacardByIdAsync(int id)
        {
            var result = await _datacard.GetdatacardByIdAsync(id);
            return Ok(result);
        }

        [HttpGet("paginated/datacard_allocated/{assetId}/{isAssigned}")]
        public async Task<IActionResult> RetrievePaginatedAllocateddatacardAsync([FromQuery] DatacardInventoryParams inventoryParams, int assetId, bool isAssigned = true)
        {
            var inventories = await _datacard.RetrievePaginatedAllocatedDatacardAsync(inventoryParams, assetId, isAssigned, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            Response.AddPaginationHeader(inventories.CurrentPage, inventories.PageSize, inventories.TotalCount, inventories.TotalPages);
            return Ok(inventories);
        }

        [HttpGet("excel-export")]
        public async Task<IActionResult> ExcelExportAsync([FromQuery] DatacardInventoryParams inventoryParams)
        {
            var fileContents = await _datacard.ExcelExportAsync(inventoryParams, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var fileName = $"AssetInventory_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [AllowAnonymous]
        [HttpGet("export-datacard-inventory-template")]
        public async Task<IActionResult> ExportDatacardInventoryTemplate()
        {
            var fileContents = await _datacard.ExportDataInventoryTemplate();
            var fileName = $"DatacardInventoryTemplet{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpGet("active-service-providers")]
        public async Task<IActionResult> GetActivteServiceProviderAsync()
        {
            return Ok(await _datacard.GetActivteServiceProviderAsync());
        }

        [HttpGet("active-connection-types")]
        public async Task<IActionResult> GetActivteConnectionTypeAsync()
        {
            return Ok(await _datacard.GetActivteConnectionTypeAsync());
        }

        [HttpGet("import-datacard-inventory")]
        public async Task<IActionResult> ImportDatacardInventoryAsync([FromQuery] string requestNumber, [FromQuery] bool updateSapAdminCode)
        {

            //using var stream = new MemoryStream();
            //await file.CopyToAsync(stream);
            //stream.Position = 0; // Reset the stream position
            //// Call the service method
            var importResult = await _datacard.ImportDatacardInventoryAsync(requestNumber, updateSapAdminCode, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            return Ok(importResult);
        }

        [HttpPost("validate-and-dump-asset-inventory")]
        public async Task<IActionResult> ValidateAndDumpDatacardInventoryFileAsync(IFormFile file)
        {

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            stream.Position = 0; // Reset the stream position
            // Call the service method
            var importResult = await _datacard.ValidateDatacardExcelAndDumpAsync(stream, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            return Ok(importResult);
        }

       
    }
}
