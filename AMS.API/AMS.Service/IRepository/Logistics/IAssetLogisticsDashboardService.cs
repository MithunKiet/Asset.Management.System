using AMS.Model.Dto.Dashboard.Logistics;
using AMS.Model.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository.Logistics
{
    public interface IAssetLogisticsDashboardService
    {
        Task<Response<BLMDashboardDto>> GetAnalyticsOverviewAsync();
    }
}
