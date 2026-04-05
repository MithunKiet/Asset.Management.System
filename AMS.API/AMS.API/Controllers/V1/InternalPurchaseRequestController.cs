using AMS.API.Extensions;
using AMS.Model.Dto.Request.InternalPurchaseRequest;
using AMS.Model.Pagging;
using AMS.Service.IRepository;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{
    public class InternalPurchaseRequestController(IInternalPurchaseRequestService iprService) : BaseAPIV1Controller
    {
        private readonly IInternalPurchaseRequestService _iprService = iprService;

        [HttpPost("create-update")]
        public async Task<IActionResult> CreateUpdateAsync([FromBody] InternalPurchaseRequestReqDto dto)
        {
            return Ok(await _iprService.CreateUpdateAsync(dto, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpGet("paginated")]
        public async Task<IActionResult> RetrievePaginatedAsync([FromQuery] InternalPurchaseRequestParams iprParams)
        {
            var requests = await _iprService.RetrievePaginatedAsync(iprParams);
            Response.AddPaginationHeader(requests.CurrentPage, requests.PageSize, requests.TotalCount, requests.TotalPages);
            return Ok(requests);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteAsync([FromQuery] int id)
        {
            return Ok(await _iprService.DeleteAsync(id, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpPost("approve")]
        public async Task<IActionResult> ApproveAsync([FromQuery] int id)
        {
            return Ok(await _iprService.ApproveAsync(id, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpPost("reject")]
        public async Task<IActionResult> RejectAsync([FromQuery] int id, [FromBody] RejectRequestDto rejectDto)
        {
            return Ok(await _iprService.RejectAsync(id, User.FindFirst(ClaimTypes.NameIdentifier)?.Value, rejectDto?.Remark));
        }

        [HttpGet("approval-config")]
        public async Task<IActionResult> GetApprovalConfigAsync()
        {
            return Ok(await _iprService.GetApprovalConfigAsync());
        }
    }

    public class RejectRequestDto
    {
        public string? Remark { get; set; }
    }
}
