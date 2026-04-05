using AMS.Service.IRepository.Logistics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AMS.API.Controllers.V1.Logistics
{
    [Route("api/v{version:apiVersion}/logistics/dashboard")]
    public class DashboardController : BaseAPIV1Controller
    {
        private readonly IAssetLogisticsDashboardService _analyticsService;

        public DashboardController(IAssetLogisticsDashboardService analyticsService)
        {
            _analyticsService = analyticsService;
        }

        /// <summary>
        /// Gets analytics overview for the logged-in BLM user (warehouse-specific).
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetOverviewAsync()
        {
            var response = await _analyticsService.GetAnalyticsOverviewAsync();
            return Ok(response);
        }
    }
}
