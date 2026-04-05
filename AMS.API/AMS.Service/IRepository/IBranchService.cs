using AMS.Model.Dto.MappingDto;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Entities.Mapping;
using AMS.Model.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository
{
    public interface IBranchService
    {
        Task<Response<BranchMasterDto>> CreateBranchAsync(BranchMasterDto branch, string userId);
        Task<Response<List<BranchDto>>> GetBranchAsync();
        Task<Response<List<BranchDto>>> GetActivteBranchAsync();
        Task<Response<BranchDto>> UpdateBranchStatusAsync(int id, int userId);
        Task<Response<BranchDto>> DeleteBranchAsync(int id, int userId);
        Task<byte[]> ExcelExportAsync();
        Task<Response<List<BranchLocationMappingDto>>> GetMappedLocationsByBranchAsync(int branchId);
        Task<Response<object>> CreateBranchLocationMappingAsync(IEnumerable<BranchLocationRequestDto> branchLocations);
        
    }
}
