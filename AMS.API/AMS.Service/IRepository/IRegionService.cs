using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Pagging;
using AMS.Model.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository
{
    public interface IRegionService
    {
        Task<Response<RegionMasterDto>> CreateRegionAsync(RegionMasterDto region, string userId);
        Task<Response<List<RegionDto>>> GetRegionAsync();
        Task<Response<List<RegionDto>>> GetActiveRegionsAsync();
        Task<Response<RegionDto>> UpdateRegionStatusAsync(int id, int userId);
        Task<Response<RegionDto>> DeleteRegionAsync(int id, int userId);
        Task<Response<Pagination<RegionDto>>> GetRegionPaginationAsync(PaginationParams productParams);

        Task<byte[]> ExcelExportAsync();
    }
}
