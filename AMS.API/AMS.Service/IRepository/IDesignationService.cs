using AMS.Model.Dto.MappingDto;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Entities.Dto;
using AMS.Model.Entities.Mapping;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;

namespace AMS.Service.IRepository
{
    public interface IDesignationService
    {
        Task<Response<DesignationMasterDto>> CreateDesignationAsync(DesignationMasterDto designation, string userId);
        Task<Response<List<DesignationDto>>> GetDesignationAsync();
        Task<Response<DesignationDto>> UpdateDesignationStatusAsync(int id, int userId);
        Task<Response<DesignationDto>> DeleteDesignationAsync(int id, int userId);
        Task<PagedList<DesignationDto>> RetrievePaginatedDesignationsAsync(BrandParams designationsParams);

        Task<PagedList<DesignationDepartmentMappingNameOnlyDto>> RetrievePaginatedDepartmentDesignationsAsync(DesignationDepartmentParam designationDepartmentParam);
        Task<byte[]> ExcelExportAsync();

        Task<byte[]> ExcelExportMappingAsync();

        Task<Response<object>> CreateDesignationDepartmentMappingAsync(IEnumerable<DesignationDepartmentRequestDto> designationDepartmentRequestDto);

        Task<Response<List<DesignationDepartmentMappingDto>>> GetMappedDesignationsByDepartmentAsync(int departmentId);
    }
}
