using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository
{
    public interface IOrganizationService
    {
        Task<Response<OrganizationMasterDto>> CreateOrganizationAsync(OrganizationMasterDto organization, string userId);
        Task<Response<List<OrganizationDto>>> GetOrganizationAsync();
        Task<Response<List<OrganizationDepartmentDto>>> GetDepartmentByOrganizationAsync(int organizationId);
        Task<Response<OrganizationDto>> UpdateOrganizationStatusAsync(int id, int userId);
        Task<Response<OrganizationDto>> DeleteOrganizationAsync(int id, int userId);
        Task<byte[]> ExcelExportAsync();
    }
}
