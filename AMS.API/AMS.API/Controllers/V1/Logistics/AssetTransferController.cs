using AMS.Model.Dto.Logistics.RepairMaintenance;
using AMS.Model.Dto.Logistics.Transfer;
using AMS.Service.IRepository.Logistics;
using AMS.Service.Repository.Logistics;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AMS.API.Controllers.V1.Logistics
{
    [Route("api/v{version:apiVersion}/logistics/assets/transfer")]

    public class AssetTransferController(IAssetTransferService transferService, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment env) : BaseAPIV1Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly IWebHostEnvironment _env = env;
        // POST /
        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] List<TransferRequestDto> requests)
            => Ok(await transferService.ExecuteManageTransferRequestAsync(requests));

        // GET /items?status=Pending
        [HttpGet("details")]
        public async Task<IActionResult> GetFilteredItemsAsync([FromQuery] TransferDetailsRequestFilterDto filter)
            => Ok(await transferService.GetFilteredTransferDetailsAsync(filter));

        [HttpPost("approve")]
        public async Task<IActionResult> ApproveTransfersItemsAsync([FromBody] List<int> ids)
            => Ok(await transferService.ApproveTransferDetailsAsync(ids));

        [HttpPost("reject")]
        public async Task<IActionResult> RejectTransferDetailsAsync([FromBody] List<int> ids)
            => Ok(await transferService.RejectTransferDetailsAsync(ids));

        [HttpGet("approved")]
        public async Task<IActionResult> GetApprovedTransferDetailsAsync([FromQuery] TransferDetailsRequestFilterDto filter)
            => Ok(await transferService.GetApprovedTransferDetailsAsync(filter));

        [HttpGet("in-transit")]
        public async Task<IActionResult> GetInTransitFilteredTransferDetailsAsync([FromQuery] TransferDetailsRequestFilterDto filter)
            => Ok(await transferService.GetInTransitFilteredTransferDetailsAsync(filter));

        [HttpPost("{transferDetailId}/upload-file")]
        public async Task<IActionResult> UploadTransferDocsAsync([FromForm] IFormFile file, int transferDetailId)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }
            var url = _httpContextAccessor.HttpContext.Request.Scheme + "://" + _httpContextAccessor.HttpContext.Request.Host.ToString() + "/";
            return Ok(await transferService.UploadTransferDocsAsync(file, transferDetailId, _env.ContentRootPath, url));
        }

        [HttpPost("update-dispatch-details")]
        public async Task<IActionResult> UpdateDispatchDetailsAsync([FromBody] UpdateDispatchDetailDto request)
            => Ok(await transferService.UpdateDispatchDetailsAsync(request));


        [HttpPost("dispatch-details/bulk-update")]
        public async Task<IActionResult> UpdateDispatchDetailsAsync([FromBody] List<UpdateDispatchDetailDto> request)
            => Ok(await transferService.UpdateDispatchDetailsAsync(request));

        // GET: /requests/export
        [HttpGet("details/export")]
        public async Task<IActionResult> ExportTransferAssetDetailsAsync([FromQuery] TransferDetailsRequestFilterDto filter)
        {
            var fileBytes = await transferService.ExportTransferAssetDetailsAsync(filter);
            var fileName = $"TransferAssetDetails_Export_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpPost("acceptance")]
        public async Task<IActionResult> TransferAcceptanceDetailsAsync([FromBody] List<int> ids)
            => Ok(await transferService.TransferAcceptanceDetailsAsync(ids));

        

    }

}