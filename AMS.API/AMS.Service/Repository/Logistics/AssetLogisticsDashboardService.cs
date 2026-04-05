using AMS.Model.Dto;
using AMS.Model.Dto.Dashboard.Logistics;
using AMS.Model.Response;
using AMS.Service.IRepository.Logistics;
using AMS.Service.Notifications;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Repository.Logistics
{
    public class AssetLogisticsDashboardService(IConfiguration config, IdentityContextDto identityContext) : IAssetLogisticsDashboardService
    {
        private readonly IConfiguration _config = config;
        private readonly IdentityContextDto _identityContext = identityContext;

        public async Task<Response<BLMDashboardDto>> GetAnalyticsOverviewAsync()
        {
            var result = new BLMDashboardDto();

            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            using var multi = await connection.QueryMultipleAsync(
                "SP_BLMDashboard",
                new { LoggedUserId = _identityContext.UserId },
                commandType: CommandType.StoredProcedure);

            var requestStatus = (await multi.ReadAsync<StatusSummaryDto>()).ToList();
            var itemStatus = (await multi.ReadAsync<StatusSummaryDto>()).ToList();
            var assetSummary = (await multi.ReadAsync<AssetStatusSummaryDto>()).ToList();

            result.RequestStatus = requestStatus;
            result.ItemStatus = itemStatus;
            result.AssetSummary = assetSummary;

            return new Response<BLMDashboardDto>(
                result,
                true,
                "Dashboard data fetched successfully."
            );
        }
    }
}
