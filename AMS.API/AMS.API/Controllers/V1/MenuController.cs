using AMS.Model.Dto;
using AMS.Model.Dto.MasterDto;
using AMS.Service.IRepository;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.Design;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{
    public class MenuController(IMenuService menuService, ILogger<MenuController> logger) : BaseAPIV1Controller
    {
        private readonly IMenuService _menuService = menuService;
        private readonly ILogger<MenuController> _logger = logger;

        [HttpGet("authorized-menus")]
        public async Task<IActionResult> GetAuthorizedMenuTreeAsync()
        {
            var userId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            return Ok(await _menuService.GetAuthorizedMenuTreeAsync(userId));
        }


        [HttpGet("get-menus-by-role/organizationId/{organizationId:int}/departmentId/{departmentId:int}/roleId/{roleId:int}")]
        public async Task<IActionResult> GetMenusByRoleAsync(int organizationId, int departmentId, int roleId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User ID not found.");
            }
            var result = await _menuService.GetMenusByRoleAsync(organizationId, departmentId, roleId);
            return Ok(result);
         }

        [HttpPost("manage-menu-access-mappings")]
        public async Task<IActionResult> ManageMenuAccessMappingsAsync([FromBody] List<RoleMenuMapping_Dto> mappings)
        {
            var result = await _menuService.ManageMenuAccessMappingsAsync(mappings);
            return Ok(result);
        }

    }
}
