using AMS.API.Extensions;
using AMS.Model.Dto.Request;
using AMS.Model.Dto.Request.Asset;
using AMS.Model.Pagging;
using AMS.Service.IRepository;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{
    [Route("api/v{version:apiVersion}/asset-inventory-verification")]
    public class AssetInventoryVerificationController(IAssetInventoryVerificationService verificationService, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment env) : BaseAPIV1Controller
    {

        [HttpGet("approvals/paginated")]
        public async Task<IActionResult> GetAssetInventoryApprovalRequestsAsync([FromQuery] AssetInventoryApprovalParams inventoryParams)
        {
            var (inventories, referenceNumber) = await verificationService.GetAssetInventoryApprovalRequestsAsync(inventoryParams);

            Response.AddPaginationHeader(
                currentPage: inventories.CurrentPage,
                itemsPerPage: inventories.PageSize,
                totalItems: inventories.TotalCount,
                totalPages: inventories.TotalPages,
                extraHeaders: new Dictionary<string, string>
                {{ "X-Reference-Number", referenceNumber }});
            return Ok(inventories);
        }



        [HttpGet("approvals/export")]
        public async Task<IActionResult> ExcelExportAsync([FromQuery] AssetInventoryApprovalParams inventoryParams)
        {
            var fileContents = await verificationService.ExportAssetInventoryApprovalRequestsAsync(inventoryParams);
            var fileName = $"AssetInventory_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpPost("approvals/{yearMonth}/files")]
        public async Task<IActionResult> UploadApprovalExcelAsync([FromForm] IFormFile file, string yearMonth)
        {
            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            stream.Position = 0;
            return Ok(await verificationService.UploadApprovalExcelAsync(stream, yearMonth));

        }
        [HttpPost("approvals/submit")]
        public async Task<IActionResult> SubmitAssetInventoryApprovalAsync([FromQuery] string referenceNumber)
        {
            return Ok(await verificationService.SubmitAssetInventoryApprovalAsync(referenceNumber));
        }

        [HttpPost("approvals/set-status")]
        public async Task<IActionResult> SetStatusAsync( [FromBody] AssetInventoryApprovalUpdateRequest request, CancellationToken cancellationToken)
        {
            return Ok(await verificationService.SetAssetInventoryApprovalStatusAsync(request, cancellationToken));
        }

        [HttpPost("approvals/process")]
        public async Task<IActionResult> ProcessAssetInventoryApprovalAsync([FromBody] ProcessAssetInventoryApprovalRequest request)
        {
            var result = await verificationService.ProcessAssetInventoryApprovalAsync(request);

            return Ok(result);
        }

        [HttpGet("summary/paginated")]
        public async Task<IActionResult> RetrievePaginatedAllocatedAssetInventoriesAsync([FromQuery] AssetInventoryVerificationFilter inventoryParams)
        {
            var inventories = await verificationService.GetAssetInventoryVerificationSummaryAsync(inventoryParams);
            Response.AddPaginationHeader(inventories.CurrentPage, inventories.PageSize, inventories.TotalCount, inventories.TotalPages);
            return Ok(inventories);
        }


    }

}
