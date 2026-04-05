using AMS.Model.Dto.Logistics.Disposal;
using AMS.Service.IRepository.Logistics.Reports;
using Microsoft.AspNetCore.Mvc;

namespace AMS.API.Controllers.V1.Logistics.Reports
{
   
    [Route("api/v{version:apiVersion}/logistics/assets/disposal/report")]
    [RequestSizeLimit(200_000_000)]
    public class AssetDisposalReportController (IAssetDisposalReportService assetDisposalReportService, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment env) : BaseAPIV1Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly IWebHostEnvironment _env = env;

        [HttpGet]
        public async Task<IActionResult> FetchAssetDisposalReportAsync([FromQuery] DisposalRequestFilterDto filter)
         => Ok(await assetDisposalReportService.FetchAssetDisposalReportAsync(filter));

        [HttpGet("export")]
        public async Task<IActionResult> ExportDisposalReportAsync([FromQuery] DisposalRequestFilterDto filter)
        {
            var fileBytes = await assetDisposalReportService.ExportDisposalReportAsync(filter);
            var fileName = $"ReportExport_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
    }

}
