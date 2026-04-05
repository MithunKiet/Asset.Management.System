using AMS.Model.Dto.MappingDto;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.Request;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Entities.Mapping;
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
    public interface ILocationService
    {
        Task<Response<LocationMasterDto>> CreateLocationAsync(LocationMasterDto state, string userId);
        
        Task<Response<LocationMasterDto>> CreateBranchLocationMappingAsync(LocationCreateDto locationDto, string userId);

        Task<Response<List<LocationDto>>> GetLocationAsync();
        Task<Response<List<LocationDto>>> GetActivteLocationAsync();
        Task<Response<List<BranchLocationDto>>> GetLocationByBranchAsync(int branchId);

        Task<Response<LocationDto>> UpdateLocationStatusAsync(int id, int userId);

        Task<Response<LocationDto>> DeleteLocationAsync(int id, int userId);
        Task<PagedList<LocationDto>> RetrievePaginatedLocationsAsync(BrandParams departmentsParams);

        Task<byte[]> ExcelExportAsync();

        Task<Response<BranchLocationMapping>> CreateLocationBranchMappingAsync(BranchLocationRequestDto locationBranchRequestDto);
        Task<Response<List<LocationDto>>> GetLocationsForLogisticsAsync();

    }
}
