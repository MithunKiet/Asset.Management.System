using AMS.Model.Dto.Dashboard.Admin;
using AMS.Model.Dto.Request.Asset;
using AMS.Service.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{

    public class DashboardController(IDashboardService dashboardService, ILogger<DashboardController> logger) : BaseAPIV1Controller
    {
        private readonly IDashboardService _dashboardService = dashboardService;
        private readonly ILogger<DashboardController> _logger = logger;


        [HttpGet("hod-asset")]
        public async Task<IActionResult> GetHODAssetDashboard()
        {
            return Ok(await _dashboardService.GetHODAssetDashboard(Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpGet("department/asset-procurement/summary/{financialYear}")]
        public async Task<IActionResult> GetAssetProcurementYearlySummaryAsync(int financialYear)
        {
            return Ok(await _dashboardService.GetAssetProcurementYearlySummaryAsync(financialYear));
        }

        [HttpPost("department/asset-procurement/summary")]
        public async Task<IActionResult> GetSummary([FromBody] AssetProcurementSummaryRequestDto request)
        {
            return Ok(await _dashboardService.GetAssetProcurementSummaryAsync(request));
        }

        [HttpPost("admin-dashboard-summary")]
        public async Task<IActionResult> GetAdminDashboardSummary(AdminDashboardDto adminDashboardDto)
        {
            var result = await _dashboardService.GetAdminDashboardSummaryAsync(adminDashboardDto);
            return Ok(result);
        }

        [HttpGet("user-dashboard-summary")]
        public async Task<IActionResult> UserDashboardSummary()
        {
            return Ok(await _dashboardService.GetUserDashboardSummary());
        }
    }
}
