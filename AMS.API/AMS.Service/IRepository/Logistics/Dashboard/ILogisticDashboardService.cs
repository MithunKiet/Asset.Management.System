using AMS.Model.Dto.Logistics.Dashboard;
using AMS.Model.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository.Logistics.Dashboard
{
    public interface ILogisticsDashboardService
    {
        Task<Response<AssetDashboardResponseDto>> GetLogisticsDashboardMetricsAsync(AssetDashboardRequestDto request);
        Task<Response<WarehousePendingRequestsSummaryDto>> GetWarehousePendingRequestsAsync(WarehousePendingRequestsDto request);
    }
}
