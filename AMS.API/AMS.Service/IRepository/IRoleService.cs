using AMS.Model.Dto.MasterDto;
using AMS.Model.Entities.IdentityTables;
using AMS.Model.Response;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository
{
    public interface IRoleService
    {
        Task<Response<List<AppRoleDto>>> GetAllRolesAsync();
    }
}
