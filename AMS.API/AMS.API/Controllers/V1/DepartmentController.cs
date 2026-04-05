using AMS.API.Extensions;
using AMS.Model.Dto;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Entities.Dto;
using AMS.Model.Pagging;
using AMS.Service.IRepository;
using AMS.Service.Repository;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{
    public class DepartmentController(IDepartmentService department, ILogger<DepartmentController> logger) : BaseAPIV1Controller
    {
        private readonly IDepartmentService _department = department;
        private readonly ILogger<DepartmentController> _logger = logger;

        [HttpPost("create-update")]
        public async Task<IActionResult> CreateDepartmentAsync(DepartmentMasterDto department)
        {
            return Ok(await _department.CreateDepartmentAsync(department, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpGet("departments")]
        public async Task<IActionResult> GetDepartmentAsync()
        {
            return Ok(await _department.GetDepartmentAsync());
        }

        [HttpGet("departments-by-org")]
        public async Task<IActionResult> GetDepartmentByOrgAsync()
        {
            return Ok(await _department.GetDepartmentByOrgAsync(User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpGet("by-user-context")]
        public async Task<IActionResult> GetModelsByUserContextAsync()
        {
            return Ok(await _department.GetDepartmentByUserContextAsync());
        }

        [HttpPatch("update-status")]
        public async Task<IActionResult> UpdateDepartmentStatusAsync([FromQuery] int id)
        {
            return Ok(await _department.UpdateDepartmentStatusAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteDepartmentAsync([FromQuery] int id)
        {
            return Ok(await _department.DeleteDepartmentAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpGet("excel-export")]
        public async Task<IActionResult> ExcelExportAsync()
        {
            var fileContents = await _department.ExcelExportAsync();
            var fileName = $"DepartmentMaster_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpGet("paginated")]
        public async Task<IActionResult> RetrievePaginatedDepartmentAsync([FromQuery] BrandParams brandParams)
        {
            var brands = await _department.RetrievePaginatedDepartmentsAsync(brandParams);
            Response.AddPaginationHeader(brands.CurrentPage, brands.PageSize, brands.TotalCount, brands.TotalPages);
            return Ok(brands);
        }

        [HttpGet("organization-mapping")]
        public async Task<IActionResult> GetDepartmentsWithOrganizationMappingAsync()
        {
            return Ok(await _department.GetDepartmentsWithOrganizationMappingAsync());
        }



        [HttpPost("map-to-organization")]
        public async Task<IActionResult> MapDepartmentToOrganization([FromBody] DepartmentMappingRequestDto request)
        {
            return Ok(await _department.MapDepartmentToOrganizationAsync(request));
        }

        [HttpDelete("unmap-to-organization")]
        public async Task<IActionResult> UnmapDepartmentFromOrganization([FromQuery] int departmentId)
        {
            var request = new DepartmentMappingRequestDto { DepartmentId = departmentId };
            return Ok(await _department.UnmapDepartmentFromOrganizationAsync(request));
        }
         
    }
}
