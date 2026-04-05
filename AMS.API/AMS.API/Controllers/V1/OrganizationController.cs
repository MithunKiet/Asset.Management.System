using AMS.Model.Dto.MasterDto;
using AMS.Service.IRepository;
using AMS.Service.Repository;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{

    public class OrganizationController(IOrganizationService organization) : BaseAPIV1Controller
    {
        private readonly IOrganizationService _organization = organization;


        [HttpPost("create-update")]
        public async Task<IActionResult> CreateOrganizationAsync(OrganizationMasterDto org)
        {
            return Ok(await _organization.CreateOrganizationAsync(org, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpGet("organizations")]
        public async Task<IActionResult> GetOrganizationAsync()
        {
            return Ok(await _organization.GetOrganizationAsync());
        }
        [AllowAnonymous]
        [HttpGet("{organizationId}/departments")]
        public async Task<IActionResult> GetDepartmentAsync(int organizationId)
        {
            return Ok(await _organization.GetDepartmentByOrganizationAsync(organizationId));
        }
        [HttpPatch("update-status")]
        public async Task<IActionResult> UpdateOrganizationStatusAsync([FromQuery] int id)
        {
            return Ok(await _organization.UpdateOrganizationStatusAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteOrganizationAsync([FromQuery] int id)
        {
            return Ok(await _organization.DeleteOrganizationAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpGet("excel-export")]
        public async Task<IActionResult> ExcelExportAsync()
        {
            var fileContents = await _organization.ExcelExportAsync();
            var fileName = $"OrganizationMaster_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

    }
}
