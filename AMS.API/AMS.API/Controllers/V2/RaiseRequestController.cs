using AMS.Model.Dto.Request.RaiseRequest;
using AMS.Service.IRepository;
using AMS.Service.Repository;
using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AMS.API.Controllers.V2
{
    [ApiVersion("2.0")]
    public class RaiseRequestController(IRaiseRequestService raiseRequestService) : BaseAPIV2Controller
    {
        private readonly IRaiseRequestService _raiseRequestService = raiseRequestService;

      

        [HttpPost("update-by-role")]
        public async Task<IActionResult> UpdateRequestByRoleAsync([FromBody] List<RequestItemStatusUpdateDto> raiesRequest)
        {
            RaiesRequestUpdateDto raiesRequesst = new RaiesRequestUpdateDto();
            return Ok(await _raiseRequestService.UpdateRequestByRoleV2Async(raiesRequest));
        }
    }
}
