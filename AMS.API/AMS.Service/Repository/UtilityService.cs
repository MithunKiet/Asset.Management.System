using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Entities.IdentityTables;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace AMS.Service.Repository
{
    public class UtilityService(UserManager<AppUser> userManager, ApplicationDbContext context)
    {
        private readonly UserManager<AppUser> _userManager = userManager;
        private readonly ApplicationDbContext _context = context;


        public async Task<UserDetailDto> GetUserByIdAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return null; // Handle user not found case
            }

            var roles = await _userManager.GetRolesAsync(user);

            return new UserDetailDto
            {
                Id = user.Id, // Assuming UserId is stored as a string (GUID) in Identity, convert it if necessary
                UserName = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                OrganizationId = user.OrganizationId,
                DepartmentId = user.DepartmentId,
                DepartmentName=await _context.DepartmentMasters.Where(x=>x.Id== user.DepartmentId).Select(x=>x.Name).FirstOrDefaultAsync(),
                Roles = [.. roles]
            };
        }
        public UserDetailDto GetUserById(string userId)
        {
            var user = _userManager.FindByIdAsync(userId).GetAwaiter().GetResult();
            if (user == null)
            {
                return null; // Handle user not found case
            }

            var roles = _userManager.GetRolesAsync(user).GetAwaiter().GetResult();

            var departmentName = _context.DepartmentMasters
                .Where(x => x.Id == user.DepartmentId)
                .Select(x => x.Name)
                .FirstOrDefault();

            return new UserDetailDto
            {
                Id = user.Id,
                UserName = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                OrganizationId = user.OrganizationId,
                DepartmentId = user.DepartmentId,
                DepartmentName = departmentName,
                Roles = [.. roles]
            };
        }

        public List<UserRolesDto> GetUserRoles(int userId)
        {
            var user = _userManager.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .OrderBy(u => u.UserName)
                .FirstOrDefault(u => u.Id == userId);
            if (user == null)
            {
                // Handle the case where the user is not found
                return new List<UserRolesDto>();
            }
            var userRolesDTO = user.UserRoles
                .Select(ur => new UserRolesDto
                {
                    Id = ur.Role.Id,
                    Name = ur.Role.Name
                })
                .ToList();

            return userRolesDTO;
        }
         


    }
}
