using AMS.Model.Dto;
using AMS.Model.Dto.InternalPurchaseRequests;
using AMS.Model.Dto.Logistics;
using AMS.Model.Dto.Logistics.RepairMaintenance;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.Request;
using AMS.Model.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository
{
    public interface IMasterDataService
    {
        Task<Response<List<AgeMasterDto>>> GetAssetAgeAsync();
        Task<Response<List<CriteriaJustificationMasterDto>>> GetJustificationCriteriaAsync();
        Task<Response<List<StockCategoryDto>>> GetStockCategoryAsync();
        Task<Response<List<ConditionMasterDto>>> GetConditionAsync();
        Task<Response<List<AssetStatusDto>>> GetAssetStatusAsync();
        Task<Response<List<StatusMasterDto>>> GetStatusAsync(int groupType);
        Task<Response<object>> GetAssetConfigurationSpecificationsAsync(string type);
        Task<Response<List<UserGroupDto>>> GetUserGroupsAsync();
        Task<Response<HardwareSpecificationDto>>  CreateHardwareSpecificationAsync( HardwareSpecificationDto request);
        Task<Response<List<ProblemMasterDto>>> GetProblemsAsync();
        Task<Response<bool>> UpsertProblemAsync(ProblemMasterRequestDto dto);
        Task<Response<bool>> DeleteProblemAsync(int id);
        Task<Response<List<SupplierTypeMasterDto>>> SupplierTypeAsync();
    }
}
