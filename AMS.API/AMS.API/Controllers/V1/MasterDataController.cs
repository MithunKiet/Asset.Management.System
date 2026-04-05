using AMS.Model.Dto.Logistics;
using AMS.Model.Dto.Request;
using AMS.Service.Helper;
using AMS.Service.IRepository;
using AMS.Service.Repository;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Web;

namespace AMS.API.Controllers.V1
{

    public class MasterDataController(IMasterDataService masterData, ILogger<TypeController> logger) : BaseAPIV1Controller
    {
        private readonly IMasterDataService _masterData = masterData;
        private readonly ILogger<TypeController> _logger = logger;

        [HttpGet("asset-age")]
        public async Task<IActionResult> GetAssetAgeAsync()
        {
            return Ok(await _masterData.GetAssetAgeAsync());
        }

        [HttpGet("justification-criteria")]
        public async Task<IActionResult> GetJustificationCriteriaAsync()
        {
            return Ok(await _masterData.GetJustificationCriteriaAsync());
        }

        [HttpGet("stock-category")]
        public async Task<IActionResult> GetStockCategoryAsync()
        {
            return Ok(await _masterData.GetStockCategoryAsync());
        }

        [HttpGet("condition")]
        public async Task<IActionResult> GetConditionAsync()
        {
            return Ok(await _masterData.GetConditionAsync());
        }

        [HttpGet("asset-status")]
        public async Task<IActionResult> GetAssetStatusAsync()
        {
            return Ok(await _masterData.GetAssetStatusAsync());
        }

        [HttpGet("status/by-group/{groupType}")]
        public async Task<IActionResult> GetStatusAsync(int groupType)
        {
            return Ok(await _masterData.GetStatusAsync(groupType));
        }

        [HttpGet("get-asset-hardware-specifications/{type}")]
        public async Task<IActionResult> GetAssetConfigurationSpecificationsAsync(string type)
        {
            return Ok(await _masterData.GetAssetConfigurationSpecificationsAsync(type));
        }

        [AllowAnonymous]
        [HttpGet("decrypt")]
        public IActionResult GetDecryptedValue([FromQuery] string encryptedData)
        {
            _logger.LogInformation("Decrypt request received with input: {EncryptedData}", encryptedData);

            if (string.IsNullOrWhiteSpace(encryptedData))
            {
                _logger.LogWarning("Encrypted data is null or empty.");
                return BadRequest(new { message = "Encrypted data is required." });
            }

            try
            {
                string encoded = HttpUtility.UrlEncode(encryptedData);
                _logger.LogDebug("URL-encoded data: {Encoded}", encoded);

                var decodedData = Uri.UnescapeDataString(encryptedData);
                _logger.LogDebug("URL-decoded data: {Decoded}", decodedData);

                var decryptedValue = AesEncryption.Decrypt(decodedData);
                _logger.LogInformation("Decryption successful.");

                return Ok(new { decryptedValue });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while decrypting the data.");
                return BadRequest(new { message = "Decryption error.", details = ex.Message });
            }
        }

        [HttpGet("user-group")]
        public async Task<IActionResult> GetUsersByGroupAsync()
        {
            return Ok(await _masterData.GetUserGroupsAsync());
        }

        [HttpPost("hardware-specifications")]
        public async Task<IActionResult> CreateHardwareSpecificationAsync([FromBody] HardwareSpecificationDto request)
        {
            return Ok(await _masterData.CreateHardwareSpecificationAsync(request));
        }

        [HttpGet("problems")]
        public async Task<IActionResult> GetProblemsAsync()
        {
            return Ok(await _masterData.GetProblemsAsync());
        }

        [HttpPost("problems")]
        public async Task<IActionResult> SaveProblemAsync([FromBody] ProblemMasterRequestDto requestDto)
        {
            return Ok(await _masterData.UpsertProblemAsync(requestDto));
        }

        
        [HttpDelete("problems/{id}")]
        public async Task<IActionResult> DeleteProblemAsync(int id)
        {
            return Ok(await _masterData.DeleteProblemAsync(id));
        }

        [HttpGet("supplier-type")]
        public async Task<IActionResult> SupplierType()
        {
            return Ok(await _masterData.SupplierTypeAsync());
        }
    }
}
