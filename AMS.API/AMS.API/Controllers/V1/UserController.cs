using AMS.API.Extensions;
using AMS.Model.Dto;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.ViewDto.Asset;
using AMS.Model.Pagging;
using AMS.Service.IRepository;
using AMS.Service.Repository;
using AMS.Service.Repository.SignalR;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Dynamic.Core;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{

    public class UserController(IUserService userService, IRoleService roleService, UserPresenceService presenceService, ILogger<UserController> logger) : BaseAPIV1Controller
    {
        private readonly UserPresenceService _presenceService = presenceService;
        private readonly IUserService _userService = userService;
        private readonly IRoleService _roleService = roleService;
        private readonly ILogger<UserController> _logger = logger;

        [AllowAnonymous]
        [HttpGet("active")]
        public IActionResult ActiveUsers()
        {
            return Ok(_presenceService.GetActiveUsers());
        }
        [HttpPost("create-user")]
        public async Task<IActionResult> CreateUserAsync(CreateUserDto createUserDto)
        {
            int createdBy = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            return Ok(await _userService.CreateUserAsync(createUserDto, createdBy));
        }

        [HttpPost("seed-user")]
        public async Task<IActionResult> SeedUserAsync()
        {
            int createdBy = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            return Ok(await _userService.SeedUserAsync(createdBy));
        }

        [HttpGet("branch-by-locationId")]
        public async Task<IActionResult> GetBranchByLocationId(int locationId)
        {
            return Ok(await _userService.GetBranchByLocationIdAsync(locationId));
        }

        [HttpGet("location-by-branchId")]
        public async Task<IActionResult> GetLocationByBranchId(int branchId)
        {
            return Ok(await _userService.GetLocationByBranchIdAsync(branchId));
        }

        [HttpGet("region-by-branchId")]
        public async Task<IActionResult> GetRegionByBranchId(int branchId)
        {
            return Ok(await _userService.GetRegionByBranchIdAsync(branchId));
        }


        [HttpGet("get-department")]
        public async Task<IActionResult> GetDepartments()
        {
            return Ok(await _userService.GetDepartmentAsync());
        }

        [HttpGet("designation-by-departmentId")]
        public async Task<IActionResult> GetDesignationByDepartmentId(int departmentId)
        {
            return Ok(await _userService.GetDesignationByDepartmentIdAsync(departmentId));
        }


        [HttpGet("get-user-roles")]
        public async Task<IActionResult> GetUserRole()
        {
            return Ok(await _roleService.GetAllRolesAsync());
        }

        [HttpGet("get-reporting-to")]
        public async Task<IActionResult> GetReportingTo(int departmentId)
        {
            return Ok(await _userService.GetReportingToAsync(departmentId));
        }

        [HttpGet("get-previously-held-by")]
        public async Task<IActionResult> GetPreviouslyHeldBy()
        {
            return Ok(await _userService.GetPreviouslyHeldByAsync(Convert.ToInt32(User.Claims.FirstOrDefault(c => c.Type == "organizationId")?.Value)));
        }


        [HttpGet("get-employee-code")]
        public async Task<IActionResult> GetEmployeeCode()
        {
            return Ok(await _userService.GenerateNewEmployeeCodeAsync());
        }

        [HttpGet("paginated")]
        public async Task<IActionResult> RetrievePaginatedUsersAsync([FromQuery] UserParams userParams)
        {

            var users = await _userService.RetrievePaginatedUserasAsync(userParams);
            Response.AddPaginationHeader(users.CurrentPage, users.PageSize, users.TotalCount, users.TotalPages);
            return Ok(users);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchOrganizationUsersAsync([FromQuery] string query, [FromQuery] int maxResults = 50, CancellationToken cancellationToken = default)
        {
            return Ok(await _userService.SearchOrganizationUsersAsync(query, maxResults, cancellationToken));
        }

        [HttpGet("users/match")]
        public async Task<IActionResult> GetOrganizationUserByExactMatchAsync([FromQuery] string query, [FromQuery] int maxResults = 50, CancellationToken cancellationToken = default)
        {
            return Ok(await _userService.GetOrganizationUserByExactMatchAsync(query, maxResults, cancellationToken));
        }

        [HttpGet("active/search")]
        public async Task<IActionResult> SearchOrganizationActiveUsersAsync([FromQuery] string query, [FromQuery] int maxResults = 50, CancellationToken cancellationToken = default)
        {
            var result = await _userService.SearchOrganizationActiveUsersAsync(query, maxResults, cancellationToken);
            return Ok(result);
        }


        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteUserAsync([FromQuery] int id)
        {
            return Ok(await _userService.DeleteUserAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpGet("excel-export")]
        public async Task<IActionResult> ExcelExportAsync([FromQuery] UserParams userParams)
        {
            var fileContents = await _userService.ExcelExportAsync(userParams, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var fileName = $"Users{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpPatch("update-status")]
        public async Task<IActionResult> UpdateUserStatusAsync([FromQuery] int id)
        {
            return Ok(await _userService.UpdateUserStatusAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }


        [HttpGet("Grouplicense-type")]
        public async Task<IActionResult> GetGroupLicenseTypeAsync()
        {
            return Ok(await _userService.GetGroupLicenseTypesAsync());
        }

        [HttpGet("export-user-template")]
        public async Task<IActionResult> ExportUserTemplate()
        {
            var fileContents = await _userService.ExportUserTemplate();
            var fileName = $"AddAssetTemplate{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpPost("validate-user-data")]
        public async Task<IActionResult> ValidateAndDumpDatacardInventoryFileAsync(IFormFile file)
        {

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            stream.Position = 0; // Reset the stream position
            // Call the service method
            var importResult = await _userService.ValidateUserExcelAndDumpAsync(stream, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            return Ok(importResult);
        }

        [HttpGet("import-user-data")]
        public async Task<IActionResult> ImportUserDataAsync([FromQuery] string requestNumber, [FromQuery] bool updateSapAdminCode)
        {
            return Ok(await _userService.ImportUserDataAsync(requestNumber, updateSapAdminCode, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpGet("department-list")]
        public async Task<IActionResult> DepartmentListAsync(int id)
        {
            return Ok(await _userService.GetDepartmentList(id));

        }

        [HttpPost("map-departments")]
        public async Task<IActionResult> MapDepartments([FromBody] MapDepartmentRequest request)
        {
            var response = await _userService.MapDepartmentsAsync(request);
            if (!response.IsSucceeded)
                return BadRequest(response);
            return Ok(response);
        }



        #region SBU Mapping

        [HttpGet("{userId}/sbu-department-mappings")]
        public async Task<IActionResult> GetSBUDepartmentsByUserAsync(int userId)
        {
            return Ok(await _userService.GetSBUDepartmentsByUserAsync(userId));
        }

        [HttpPost("map-sbu-departments")]
        public async Task<IActionResult> SaveSBUDepartmentsByUserAsync([FromBody] AMS.Model.Dto.MappingDto.UserSbuDepartmentMappingDto request)
        {
            // Ensure this method is implemented in IUserService and UserService
            return Ok(await _userService.SaveSBUDepartmentsByUserAsync(request));
        }

        #endregion


        #region BM Mapping

        [HttpGet("{userId}/bm-branch-mappings")]
        public async Task<IActionResult> GetBMBranchByUserAsync(int userId)
        {
            return Ok(await _userService.GetBMBranchByUserAsync(userId));
        }

        [HttpPost("map-bm-branches")]
        public async Task<IActionResult> SaveBMBranchByUserAsync([FromBody] AMS.Model.Dto.MappingDto.UserBcmBranchMappingDto request)
        {
            // Ensure this method is implemented in IUserService and UserService
            return Ok(await _userService.SaveBMBranchByUserAsync(request));
        }

        #endregion

        #region BCM Mapping

        [HttpGet("{userId}/bcm-location-mappings")]
        public async Task<IActionResult> GetBCMLocationByUserAsync(int userId)
        {
            return Ok(await _userService.GetBCMLocationByUserAsync(userId));
        }

        [HttpPost("map-bcm-locations")]
        public async Task<IActionResult> SaveBCMLocationByUserAsync([FromBody] AMS.Model.Dto.MappingDto.UserBcmLocationMappingDto request)
        {
            // Ensure this method is implemented in IUserService and UserService
            return Ok(await _userService.SaveBCMLocationByUserAsync(request));
        }

        #endregion

    }
}
