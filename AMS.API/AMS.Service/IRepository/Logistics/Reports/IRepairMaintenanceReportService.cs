using AMS.Model.Dto.Logistics.RepairMaintenance;
using AMS.Model.Helper;
using AMS.Model.Pagging.Logistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository.Logistics.Reports
{
    public interface IRepairMaintenanceReportService
    {
        Task<PagedList<AssetRepairMaintenanceItemViewDto>> GetPaginatedRepairMaintenanceAsync(RepairMaintenanceParam filter);
        Task<byte[]> RepairMaintenanceExcelExportAsync(RepairMaintenanceParam inventoryParams);

    }
}
