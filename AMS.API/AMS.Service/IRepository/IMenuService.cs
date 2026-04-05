using AMS.Model.Dto;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository
{
    public interface IMenuService
    {
        Task<Response<List<MenuDto>>> GetAuthorizedMenuTreeAsync(int userId);

        Task<Response<List<RoleMenuDto>>> GetMenusByRoleAsync(int organizationId, int departmentId, int roleId);

        //Task<Response<List<RoleMenuMapping_Dto>>> SaveRoleMenuMappingsAsync(int userId, List<RoleMenuMapping_Dto> mappings);
        Task<Response<string>> ManageMenuAccessMappingsAsync(List<RoleMenuMapping_Dto> mappings);


    }
}
