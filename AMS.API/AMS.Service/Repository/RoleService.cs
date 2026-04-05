using AMS.Model.Dto.MasterDto;
using AMS.Model.Entities.IdentityTables;
using AMS.Model.Response;
using AMS.Service.IRepository;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Repository
{
    public class RoleService: IRoleService
    {
        private readonly RoleManager<AppRole> _roleManager;
        private readonly IMapper _mapper;

        public RoleService(RoleManager<AppRole> roleManager, IMapper mapper)
        {
            _roleManager = roleManager;
            _mapper = mapper;
        }

        public async Task<Response<List<AppRoleDto>>> GetAllRolesAsync()
        {
            var roles = await _roleManager.Roles
                .Select(role => new AppRoleDto
                {
                    Id = role.Id,
                    Name = role.Name,
                    NormalizedName = role.NormalizedName
                })
                .ToListAsync();

            return new Response<List<AppRoleDto>>(
                roles,
                roles.Any(), // ✅ Success is `true` if there are roles
                roles.Any() ? "Roles fetched successfully." : "No roles found."
            );
        }

    }
}
