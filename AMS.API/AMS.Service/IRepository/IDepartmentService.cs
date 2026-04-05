using AMS.Model.Dto;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Entities.Dto;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository
{
    public interface IDepartmentService
    {
        Task<Response<DepartmentMasterDto>> CreateDepartmentAsync(DepartmentMasterDto department, string userId);
        Task<Response<List<DepartmentDto>>> GetDepartmentAsync();
        Task<Response<List<OrganizationDepartmentDto>>> GetDepartmentByOrgAsync(string userId);
        Task<Response<List<DepartmentDto>>> GetDepartmentByUserContextAsync();
        Task<Response<DepartmentDto>> UpdateDepartmentStatusAsync(int id, int userId);
        Task<Response<DepartmentDto>> DeleteDepartmentAsync(int id, int userId);
        Task<PagedList<DepartmentDto>> RetrievePaginatedDepartmentsAsync(BrandParams departmentsParams);
        Task<byte[]> ExcelExportAsync();
        Task<Response<List<DepartmentDto>>> GetDepartmentsWithOrganizationMappingAsync();
        Task<Response<string>> MapDepartmentToOrganizationAsync(DepartmentMappingRequestDto request);
        Task<Response<string>> UnmapDepartmentFromOrganizationAsync(DepartmentMappingRequestDto request);
    }
}
