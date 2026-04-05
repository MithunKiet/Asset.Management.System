using AMS.Model.Dto.MappingDto;
using AMS.Model.Dto.MasterDto;
using AMS.Service.IRepository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{

    public class BranchesController(IBranchService branch, ILogger<BranchesController> logger) : BaseAPIV1Controller
    {
        private readonly IBranchService _branch = branch;
        private readonly ILogger<BranchesController> _logger = logger;

        [HttpPost("create-update")]
        public async Task<IActionResult> CreateBranchAsync(BranchMasterDto branch)
        {
            return Ok(await _branch.CreateBranchAsync(branch, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpGet]
        public async Task<IActionResult> GetBranchAsync()
        {
            return Ok(await _branch.GetBranchAsync());
        }

        [HttpGet("active-branches")]
        public async Task<IActionResult> GetActivteBranchAsync()
        {
            return Ok(await _branch.GetActivteBranchAsync());
        }

        [HttpPatch("update-status")]
        public async Task<IActionResult> UpdateBranchStatusAsync([FromQuery] int id)
        {
            return Ok(await _branch.UpdateBranchStatusAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteBranchAsync([FromQuery] int id)
        {
            return Ok(await _branch.DeleteBranchAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpGet("excel-export")]
        public async Task<IActionResult> ExcelExportAsync()
        {
            var fileContents = await _branch.ExcelExportAsync();
            var fileName = $"BranchMaster_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpGet("{branchId}/locations")]
        public async Task<IActionResult> GetMappedDesignations(int branchId)
        { 
            return Ok(await _branch.GetMappedLocationsByBranchAsync(branchId));
        }

        [HttpPost("branch-location-mapping")]
        public async Task<IActionResult> CreateBranchLocationMapping(IEnumerable<BranchLocationRequestDto> branchLocations)
        {
            return Ok(await _branch.CreateBranchLocationMappingAsync(branchLocations));
        }

    }
}
