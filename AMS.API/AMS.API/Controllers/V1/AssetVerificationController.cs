using AMS.API.Extensions;
using AMS.Model.Dto.Request.AssetVerification;
using AMS.Model.Pagging;
using AMS.Service.IRepository;
using Microsoft.AspNetCore.Mvc;

namespace AMS.API.Controllers.V1
{
    [Route("api/v{version:apiVersion}/asset-verification")]
    public class AssetVerificationController : BaseAPIV1Controller
    {
        private readonly IAssetVerificationService _assetVerificationService;
        private readonly IWebHostEnvironment _environment;

        public AssetVerificationController(IAssetVerificationService assetVerificationService, IWebHostEnvironment environment)
        {
            _assetVerificationService = assetVerificationService;
            _environment = environment;
        }

        [HttpPost("cycles/trigger")]
        public async Task<IActionResult> TriggerCycleAsync([FromBody] TriggerVerificationCycleRequest request, CancellationToken cancellationToken)
        {
            return Ok(await _assetVerificationService.TriggerVerificationCycleAsync(request, cancellationToken));
        }

        [HttpGet("assets")]
        public async Task<IActionResult> GetAssetsByUserAsync([FromQuery] AssetVerificationQueryParams queryParams, CancellationToken cancellationToken)
        {
            var data = await _assetVerificationService.GetAssetsByUserAsync(queryParams, cancellationToken);
            Response.AddPaginationHeader(data.CurrentPage, data.PageSize, data.TotalCount, data.TotalPages);
            return Ok(data);
        }

        [HttpPost("submit")]
        public async Task<IActionResult> SubmitVerificationAsync([FromBody] SubmitAssetVerificationRequest request, CancellationToken cancellationToken)
        {
            return Ok(await _assetVerificationService.SubmitAssetVerificationAsync(request, cancellationToken));
        }

        [HttpPost("review")]
        public async Task<IActionResult> ReviewVerificationAsync([FromBody] ReviewVerificationRequest request, CancellationToken cancellationToken)
        {
            return Ok(await _assetVerificationService.ReviewVerificationAsync(request, cancellationToken));
        }

        [HttpPost("finalize")]
        public async Task<IActionResult> FinalizeVerificationAsync([FromBody] FinalizeVerificationRequest request, CancellationToken cancellationToken)
        {
            return Ok(await _assetVerificationService.FinalizeVerificationAsync(request, cancellationToken));
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardStatsAsync([FromQuery] int verificationCycleId, CancellationToken cancellationToken)
        {
            return Ok(await _assetVerificationService.GetDashboardStatsAsync(verificationCycleId, cancellationToken));
        }

        [HttpPost("reminders/send")]
        public async Task<IActionResult> SendRemindersAsync([FromBody] SendReminderRequest request, CancellationToken cancellationToken)
        {
            return Ok(await _assetVerificationService.SendRemindersAsync(request, cancellationToken));
        }

        [HttpPost("assets/{assetInventoryId:int}/damage-image")]
        public async Task<IActionResult> UploadDamageImageAsync([FromRoute] int assetInventoryId, [FromForm] IFormFile image)
        {
            if (image == null || image.Length == 0)
            {
                return BadRequest("Image file is required.");
            }

            var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            if (!allowedExtensions.Contains(extension))
            {
                return BadRequest("Only image formats are allowed: .jpg, .jpeg, .png, .webp");
            }

            var uploadsRoot = Path.Combine(_environment.WebRootPath, "uploads", "asset-verification", assetInventoryId.ToString());
            Directory.CreateDirectory(uploadsRoot);

            var fileName = $"damage_{DateTime.UtcNow:yyyyMMddHHmmss}_{Guid.NewGuid():N}{extension}";
            var savePath = Path.Combine(uploadsRoot, fileName);

            await using (var stream = new FileStream(savePath, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            var relativePath = $"/uploads/asset-verification/{assetInventoryId}/{fileName}";
            return Ok(new { AssetInventoryId = assetInventoryId, FilePath = relativePath });
        }
    }
}
