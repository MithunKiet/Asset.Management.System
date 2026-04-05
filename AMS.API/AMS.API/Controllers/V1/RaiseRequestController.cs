using AMS.API.Extensions;
using AMS.Model.Dto.Request.RaiseRequest;
using AMS.Model.Pagging;
using AMS.Service.IRepository;
using AMS.Service.Repository;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{

    public class RaiseRequestController(IRaiseRequestService raiseRequestService) : BaseAPIV1Controller
    {
        private readonly IRaiseRequestService _raiseRequestService = raiseRequestService;

        [HttpGet("asset-accessories")]
        public async Task<IActionResult> GetAssetAccessoriesForRieseRequestAsync()
        {
            return Ok(await _raiseRequestService.GetAssetAccessoriesForRieseRequestAsync());
        }


        [HttpPost("raies-request")]
        public async Task<IActionResult> RaiesRequestAsync([FromBody] RaiesRequestDto raiesRequests)
        {
            return Ok(await _raiseRequestService.RaiesRequestAsync(raiesRequests));
        }


        [HttpPost("update-by-role")]
        public async Task<IActionResult> UpdateRequestByRoleAsync([FromBody] RaiesRequestUpdateDto raiesRequest)
        {
            return Ok(await _raiseRequestService.UpdateRequestByRoleAsync(raiesRequest));
        }

        [HttpGet("paginated")]
        public async Task<IActionResult> RetrievePaginatedRaiseRequestAsync([FromQuery] RaiesRequestHeaderParam param)
        {
            var inventories = await _raiseRequestService.RetrievePaginatedRaiseRequestAsync(param);
            Response.AddPaginationHeader(inventories.CurrentPage, inventories.PageSize, inventories.TotalCount, inventories.TotalPages);
            return Ok(inventories);
        }

        [HttpGet("{raiesRequestHeaderId}/details")]
        public async Task<IActionResult> GetRaiesRequestDetailsByHeaderId(int raiesRequestHeaderId)
        {
            return Ok(await _raiseRequestService.GetRaiesRequestDetailsByHeaderId(raiesRequestHeaderId));
        }



        [HttpGet("raise-requests/by-role")]
        public async Task<IActionResult> GetRaiseRequestHeadersByRoleAsync([FromQuery] RaiseRequestHeaderQuery headerQuery)
        {
            return Ok(await _raiseRequestService.GetRaiseRequestHeadersByRoleAsync(headerQuery));
        }


        [HttpGet("raise-requests/pending/by-role")]
        public async Task<IActionResult> GetRaiseRequestHeadersByRoleAsync()
        {
            var result = await _raiseRequestService.GetPendingRaiseRequestHeadersByRoleAsync();
            return Ok(result);
        }



        [HttpGet("user-raise-request-headers")]
        public async Task<IActionResult> GetPaginatedAllUserRaiseRequestHeadersAsync([FromQuery] RaiesRequestHeaderParam param)
        {
            var inventories = await _raiseRequestService.GetUserRaiseRequestHeadersPagedAsync(param, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            Response.AddPaginationHeader(inventories.CurrentPage, inventories.PageSize, inventories.TotalCount, inventories.TotalPages);
            return Ok(inventories);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteRaiesRequestAsync([FromQuery] int id)
        {
            return Ok(await _raiseRequestService.DeleteRaiesRequestAsync(id));
        }

    }
}
