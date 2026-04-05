using AMS.API.Extensions;
using AMS.Model.Dto.MappingDto;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.Request;
using AMS.Model.Pagging;
using AMS.Service.IRepository;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace AMS.API.Controllers.V1
{
    
    public class LocationController(ILocationService location, ILogger<LocationController> logger) : BaseAPIV1Controller
    {

        private readonly ILocationService _location = location;
        private readonly ILogger<LocationController> _logger = logger;

        [HttpPost("create-update")]
        public async Task<IActionResult> CreateLocationAsync(LocationMasterDto location)
        {
            return Ok(await _location.CreateLocationAsync(location, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }
        [HttpPost("branch-mapping")]
        public async Task<IActionResult> CreateLocationAsync(LocationCreateDto location)
        {
            return Ok(await _location.CreateBranchLocationMappingAsync(location, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpGet("locations")]
        public async Task<IActionResult> GetLocationAsync()
        {
            return Ok(await _location.GetLocationAsync());
        }

        [HttpGet("active-locations")]
        public async Task<IActionResult> GetActivteBranchAsync()
        {
            return Ok(await _location.GetActivteLocationAsync());
        }

        [HttpPatch("update-status")]
        public async Task<IActionResult> UpdateLocationStatusAsync([FromQuery] int id)
        {
            return Ok(await _location.UpdateLocationStatusAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteLocationAsync([FromQuery] int id)
        {
            return Ok(await _location.DeleteLocationAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpGet("excel-export")]
        public async Task<IActionResult> ExcelExportAsync()
        {
            var fileContents = await _location.ExcelExportAsync();
            var fileName = $"DivisionMaster_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }


        [HttpGet("paginated")]
        public async Task<IActionResult> RetrievePaginatedDepartmentAsync([FromQuery] BrandParams brandParams)
        {
            var brands = await _location.RetrievePaginatedLocationsAsync(brandParams);
            Response.AddPaginationHeader(brands.CurrentPage, brands.PageSize, brands.TotalCount, brands.TotalPages);
            return Ok(brands);
        }

        [HttpPost("location-branch-mapping")]
        public async Task<IActionResult> CreateLocationBranchMapping(BranchLocationRequestDto locationBranchRequestDto)
        {
            return Ok(await _location.CreateLocationBranchMappingAsync(locationBranchRequestDto));
        }

        [HttpGet("by-branch")]
        public async Task<IActionResult> GetBrandsByAssetAsync([FromQuery] int branchId)
        {
            return Ok(await _location.GetLocationByBranchAsync(branchId));
        }

        [HttpGet("for-logistics")]
        public async Task<IActionResult> GetLocationsForLogisticsAsync()
        {
            return Ok(await _location.GetLocationsForLogisticsAsync());
        }

    }
}
