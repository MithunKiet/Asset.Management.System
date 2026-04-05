using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Entities.IdentityTables;
using AMS.Model.Response;
using AMS.Service.IRepository;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AMS.Service.Repository
{
    public class UsersServiceBc : IUsersServiceBc
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly IMapper _mapper;
        private readonly ApplicationDbContext _context;
        public UsersServiceBc(ApplicationDbContext context, UserManager<AppUser> userManager, IMapper mapper, RoleManager<AppRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _mapper = mapper;
            _roleManager = roleManager;
        }
      
        public async Task<Response<List<SearchUserDto>>> GetUsersBySearchAsync(int userId, string query)
        {
            if (string.IsNullOrWhiteSpace(query) || query.Trim().Length < 2)
            {
                return new Response<List<SearchUserDto>>(null, false, "Search query must be at least 2 characters long.");
            }

            query = query.Trim();

            // Fetch user organization ID
            var userOrg = await _context.Users
                .Where(u => u.Id == userId)
                .Select(u => u.OrganizationId)
                .FirstOrDefaultAsync();

            if (userOrg == null)
            {
                return new Response<List<SearchUserDto>>(null, false, "User not found.");
            }

            // Fetch department mappings for the user
            var departmentIds = await _context.UserDepartmentMappings
                .Where(mapping => mapping.UserId == userId)
                .Select(mapping => mapping.DepartmentId)
                .ToListAsync();

            // Query Users with Related Data (Efficiently Joining)
            var users = await _context.Users
                .Where(u => u.IsActive
                    && u.OrganizationId == userOrg
                    && u.DepartmentId.HasValue
                    && departmentIds.Contains(u.DepartmentId.Value)
                    && (u.UserName.Contains(query)
                        || u.EmployeeCode.Contains(query)
                        || u.WorkdayId.Contains(query)
                        || (u.FirstName + " " + u.LastName).Contains(query)))
                .Select(u => new SearchUserDto
                {
                    Id = u.Id,
                    EmployeeCode = u.EmployeeCode,
                    WorkdayId = u.WorkdayId,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    UserName = u.UserName,
                    Email = u.Email,
                    Department = _context.DepartmentMasters.Where(d => d.Id == u.DepartmentId).Select(d => d.Name).FirstOrDefault(),
                    Branch = _context.BranchMasters.Where(b => b.Id == u.BranchId).Select(b => b.Name).FirstOrDefault(),
                    Location = _context.LocationMasters.Where(l => l.Id == u.LocationId).Select(l => l.Name).FirstOrDefault()
                })
                .ToListAsync();

            return new Response<List<SearchUserDto>>(users, true, $"Found {users.Count} user(s).");
        }


    }
}
