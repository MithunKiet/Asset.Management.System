using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.Request.RaiseRequest;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Response;
using AMS.Service.IRepository;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Linq.Dynamic.Core;

namespace AMS.Service.Repository
{
    public class MenuService(ApplicationDbContext context, IConfiguration config,
        UtilityService utilityService, IdentityContextDto identityContext) : IMenuService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IConfiguration _config = config;
        private readonly UtilityService _utilityService = utilityService;
        private readonly IdentityContextDto _identityContext = identityContext;

        public async Task<Response<List<MenuDto>>> GetAuthorizedMenuTreeAsync(int userId)
        {
            // Step 1: Get Role Ids for the user
            var roleIds = await _context.UserRoles
                .Where(r => r.UserId == userId)
                .Select(r => r.RoleId)
                .ToListAsync();

            var user = await _context.Users
                .Where(u => u.Id == userId && u.IsActive == true)
                .Select(u => new { u.DepartmentId, u.OrganizationId })
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return new Response<List<MenuDto>>(null, false, "User not found.");
            }
            int? userDeptId = user.DepartmentId;
            int? userOrgId = user.OrganizationId;
            // Step 3: Get menus with matching RoleId, DepartmentId and OrganizationId
            var menus = await (
                from sub in _context.SubMenuMasters
                join mapping in _context.MenuAccessMappings
                    on sub.Id equals mapping.MenuId
                join menu in _context.MenuMasters
                    on sub.MenuId equals menu.Id
                where sub.IsActive && !sub.IsDeleted
                      && menu.IsActive && !menu.IsDeleted
                      && roleIds.Contains(mapping.RoleId)
                      && (mapping.DepartmentId == 0 || mapping.DepartmentId == userDeptId)
                      && (mapping.OrganizationId == 0 || mapping.OrganizationId == userOrgId)
                group new { sub, mapping, menu } by new
                {
                    menu.Id,
                    menu.Name,
                    menu.Route,
                    menu.Icon,
                    menu.DisplayOrder
                } into g
                orderby g.Key.DisplayOrder
                select new MenuDto
                {
                    Id = g.Key.Id,
                    Title = g.Key.Name,
                    RouterLink = g.Key.Route,
                    Icon = g.Key.Icon,
                    subItems = g.Select(x => new SubMenuDto
                    {
                        Id = x.sub.Id,
                        Title = x.sub.Name,
                        RouterLink = x.sub.Route,
                        Icon = x.sub.Icon,
                        DisplayOrder = x.sub.DisplayOrder
                    })
                    .OrderBy(x => x.DisplayOrder)
                    .ToList()
                }
            ).ToListAsync();

            var count = menus.Count;
            var message = count > 0
                ? $"Number of model(s) found: {count}"
                : "No menu found.";

            return new Response<List<MenuDto>>(menus, count > 0, message);

        }



        public async Task<Response<List<RoleMenuDto>>> GetMenusByRoleAsync(int organizationId, int departmentId, int roleId)
        {

            // Fetch all menus with submenus in a single query
            var menus = await _context.MenuMasters.Where(m => m.IsActive).OrderBy(o => o.Name)
                .Select(menu => new RoleMappingDto
                {
                    Id = menu.Id,
                    Title = menu.Name,
                    RouterLink = menu.Route,
                    Icon = menu.Icon,
                    subItems = _context.SubMenuMasters
                        .Where(sub => sub.MenuId == menu.Id).OrderByDescending(d => d.DisplayOrder)
                        .Select(sub => new RoleMenuMappingDto
                        {
                            Id = sub.Id,
                            Title = sub.Name,
                            RouterLink = sub.Route,
                            Icon = sub.Icon
                        }).ToList()
                }).ToListAsync();

            var menuIds = menus.Select(m => m.Id).ToList();
            var subMenuIds = menus.SelectMany(m => m.subItems).Select(sm => sm.Id).ToList();


            // Fetch all mappings in a single query
            var mappings = await _context.MenuAccessMappings
                .Where(a => a.OrganizationId == organizationId
                    && a.DepartmentId == departmentId
                    && a.RoleId == roleId && a.IsActive == true)
                .Select(a => new
                {
                    a.MenuId,
                    //a.IsParentMenu,
                    a.IsActive
                }).OrderBy(a => a.MenuId)
                .ToListAsync();


            var parentMenuLookup = mappings.GroupBy(m => m.MenuId).ToDictionary(g => g.Key, g => g.First().IsActive);
            var subMenuLookup = mappings.GroupBy(m => m.MenuId).ToDictionary(g => g.Key, g => g.First().IsActive);

            // Construct the final response list
            var menuDtoList = menus.Select(menu => new RoleMenuDto
            {
                Id = menu.Id,
                Title = menu.Title,
                RouterLink = menu.RouterLink,
                Icon = menu.Icon,
                IsActive = parentMenuLookup.GetValueOrDefault(menu.Id, false),
                SubMenus = [.. menu.subItems.Select(subItem => new RoleSubMenuDto
                {
                    Id = subItem.Id,
                    Title = subItem.Title,
                    RouterLink = subItem.RouterLink,
                    Icon = subItem.Icon,
                    IsActive = subMenuLookup.GetValueOrDefault(subItem.Id, false),

                })]
            }).ToList();

            var count = menuDtoList.Count;
            var message = count > 0 ? $"Number of menu(s) found: {count}" : "No menu found.";

            return new Response<List<RoleMenuDto>>(menuDtoList, count > 0, message);
        }


        public async Task<Response<string>> ManageMenuAccessMappingsAsync(List<RoleMenuMapping_Dto> mappings)
        {
            // 1. Convert details into TVP DataTable
            var detailsTable = new DataTable();
            detailsTable.Columns.Add("MenuId", typeof(int));
            detailsTable.Columns.Add("RoleId", typeof(int));
            detailsTable.Columns.Add("DepartmentId", typeof(int));
            detailsTable.Columns.Add("OrganizationId", typeof(int));
            foreach (var detail in mappings)
            {
                detailsTable.Rows.Add(detail.MenuId, detail.RoleId, detail.DepartmentId, detail.OrganizationId);
            }
            // 2. Build dynamic parameters
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserId", _identityContext.UserId);
            queryParameters.Add("@TTMenuAccessMappings", detailsTable.AsTableValuedParameter("TTMenuAccessMappings"));
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            // 3. Execute stored procedure
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var result = await connection.QueryAsync<PendingItem>(
                    sql: "SP_ManageMenuAccessMappings",
                    param: queryParameters,
                    commandType: CommandType.StoredProcedure);
            }
            // 4. Read output params
            var status = queryParameters.Get<int>("@Status");
            var message = queryParameters.Get<string>("@Message");

            return new Response<string>(message, status == 1, message: message);

        }

    }
}
