using AMS.Model.Dto.MasterDto;
using AMS.Model.Pagging;
using AMS.Service.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Drawing;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{

    public class RegionController(IRegionService region, ILogger<DivisionController> logger) : BaseAPIV1Controller
    {
        private readonly IRegionService _region = region;
        private readonly ILogger<DivisionController> logger = logger;

        [HttpPost("create-update")]
        public async Task<IActionResult> CreateRegionAsync(RegionMasterDto region)
        {
            return Ok(await _region.CreateRegionAsync(region, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpGet("regions")]
        public async Task<IActionResult> GetRegionAsync()
        {
            return Ok(await _region.GetRegionAsync());
        }
        [HttpGet("activated-regions")]
        public async Task<IActionResult> GetActiveRegionsAsync()
        {
            return Ok(await _region.GetActiveRegionsAsync());
        }

        [HttpPatch("update-status")]
        public async Task<IActionResult> UpdateRegionStatusAsync([FromQuery]int id)
        {
            return Ok(await _region.UpdateRegionStatusAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteRegionAsync([FromQuery] int id)
        {
            return Ok(await _region.DeleteRegionAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpGet("get-region-with-pagination")]
        public async Task<IActionResult> GetRegionAsync([FromQuery] PaginationParams productParams)
        {
            return Ok(await _region.GetRegionPaginationAsync(productParams));
        }

        [HttpGet("excel-export")]
        public async Task<IActionResult> ExcelExportAsync()
        {
            var fileContents = await _region.ExcelExportAsync();
            var fileName = $"RegionMaster_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

    }
}
