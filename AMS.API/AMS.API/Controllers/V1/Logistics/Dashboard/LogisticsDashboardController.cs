using AMS.API.Extensions;
using AMS.Model.Dto.Logistics.Dashboard;
using AMS.Model.Pagging.Logistics;
using AMS.Service.IRepository.Logistics.Dashboard;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMS.API.Controllers.V1.Logistics.Dashboard
{
    [Route("api/v{version:apiVersion}/logistics/dashboard")]
    public class LogisticsDashboardController(ILogisticsDashboardService dashboardService) : BaseAPIV1Controller
    {
        [HttpGet("summary")]
        public async Task<IActionResult> GetLogisticsDashboardMetricsAsync([FromQuery]AssetDashboardRequestDto request)
        {
            return Ok(await dashboardService.GetLogisticsDashboardMetricsAsync(request));
        }

        [HttpGet("pending-requests")]
        public async Task<IActionResult> GetWarehousePendingRequestsAsync([FromQuery] WarehousePendingRequestsDto request)
        {
            return Ok(await dashboardService.GetWarehousePendingRequestsAsync(request));
        }


    }
}
