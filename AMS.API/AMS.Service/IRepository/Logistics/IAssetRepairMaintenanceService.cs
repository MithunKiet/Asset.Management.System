using AMS.Model.Dto.Logistics.RepairMaintenance;
using AMS.Model.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository.Logistics
{
    public interface IAssetRepairMaintenanceService
    {
        Task<Response<List<RepairMaintenanceExestingResultDto>>> SubmitRepairRequestsAsync(List<RepairMaintenanceRequestDto> requests);
        Task<Response<List<ViewRepairMaintenanceRequestDto>>> GetRepairMaintenanceRequestsAsync(AssetRepairMaintenanceRequestFilterDto filter);
        Task<Response<List<ViewAssetRepairMaintenanceItemDto>>> GetFilteredRepairMaintenanceItemsAsync(AssetRepairMaintenanceRequestFilterDto filter);
        Task<Response<RepairMaintenanceDto>> GetRepaireRequestByRequestNumberAsync(string requestNumber);
        Task<Response<List<ViewAssetRepairMaintenanceItemDto>>> GetItemsByRequestNumberAsync(string requestNumber);
        Task<Response<string>> UpdateRequestStatusAsync(UpdateRepairStatusDto request);
        Task<Response<bool>> UpdateInspectionDateAsync(UpdateRepairStatusDto request);
        Task<Response<bool>> UpdateNonRepairableAsync(UpdateRepairStatusDto request);
        Task<byte[]> ExportRepairMaintenanceAsync(AssetRepairMaintenanceRequestFilterDto filter);
    }
}
