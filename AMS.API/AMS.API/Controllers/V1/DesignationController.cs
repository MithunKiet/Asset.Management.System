using AMS.API.Extensions;
using AMS.Model.Dto.MappingDto;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Entities.Dto;
using AMS.Model.Pagging;
using AMS.Service.IRepository;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{

    public class DesignationController(IDesignationService designation, ILogger<DesignationController> logger) : BaseAPIV1Controller
    {
        private readonly IDesignationService _designation = designation;
        private readonly ILogger<DesignationController> _logger = logger;

        [HttpPost("create-update")]
        public async Task<IActionResult> CreateDesignationAsync(DesignationMasterDto designation)
        {
            return Ok(await _designation.CreateDesignationAsync(designation, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }


        [HttpGet("designations")]
        public async Task<IActionResult> GetDesignationAsync()
        {
            return Ok(await _designation.GetDesignationAsync());
        }

        [HttpPatch("update-status")]
        public async Task<IActionResult> UpdateDesignationStatusAsync([FromQuery] int id)
        {
            return Ok(await _designation.UpdateDesignationStatusAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteDesignationAsync([FromQuery] int id)
        {
            return Ok(await _designation.DeleteDesignationAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpGet("excel-export")]
        public async Task<IActionResult> ExcelExportAsync()
        {
            var fileContents = await _designation.ExcelExportAsync();
            var fileName = $"DesignationMaster_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpGet("paginated")]
        public async Task<IActionResult> RetrievePaginatedDesignationAsync([FromQuery] BrandParams brandParams)
        {
            var brands = await _designation.RetrievePaginatedDesignationsAsync(brandParams);
            Response.AddPaginationHeader(brands.CurrentPage, brands.PageSize, brands.TotalCount, brands.TotalPages);
            return Ok(brands);
        }

        [HttpGet("paginatedDesignationDepartment")]
        public async Task<IActionResult> RetrievePaginatedDepartmentDesignationAsync([FromQuery] DesignationDepartmentParam designationDepartmentParam)
        {
            var brands = await _designation.RetrievePaginatedDepartmentDesignationsAsync(designationDepartmentParam);
            Response.AddPaginationHeader(brands.CurrentPage, brands.PageSize, brands.TotalCount, brands.TotalPages);
            return Ok(brands);
        }

        [HttpPost("designation-department-mapping")]
        public async Task<IActionResult> CreateDesignationDepartmentMapping(IEnumerable<DesignationDepartmentRequestDto> designationDepartmentRequestDto)
        {
            return Ok(await _designation.CreateDesignationDepartmentMappingAsync(designationDepartmentRequestDto));
        }

        [HttpGet("excel-export-mapping")]
        public async Task<IActionResult> ExcelExportMappingAsync()
        {
            var fileContents = await _designation.ExcelExportMappingAsync();
            var fileName = $"DesignationDepartmentMapping_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpGet("mapped-by-department/{departmentId}")]
        public async Task<IActionResult> GetMappedDesignations(int departmentId)
        {
            return Ok(await _designation.GetMappedDesignationsByDepartmentAsync(departmentId));
        }

    }

}
