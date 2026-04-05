using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.Dashboard.Logistics;
using AMS.Model.Dto.Logistics.Dashboard;
using AMS.Model.Enums;
using AMS.Model.Response;
using AMS.Service.Helper;
using AMS.Service.IRepository.Logistics.Dashboard;
using AutoMapper;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace AMS.Service.Repository.Logistics.Dashboard
{
    public class LogisticDashboardService(ApplicationDbContext context, IConfiguration config, IMapper mapper, IdentityContextDto identityContext, UtilityService utilityService) : ILogisticsDashboardService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IMapper _mapper = mapper;
        private readonly IdentityContextDto _identityContext = identityContext;
        private readonly IConfiguration _config = config;
        private readonly UtilityService _utilityService = utilityService;


        public async Task<Response<AssetDashboardResponseDto>> GetLogisticsDashboardMetricsAsync(AssetDashboardRequestDto request)
        {
            var result = new AssetDashboardResponseDto();

            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetLogisticsDashboardSummary",
                new
                {
                    LoggedUserId = _identityContext.UserId,
                    DepartmentId = _identityContext.DepartmentId,
                    WarehouseId = request.WarehouseId
                },
                commandType: CommandType.StoredProcedure);

            var ownershipAssets = (await multi.ReadAsync<OwnershipAssetDto>()).ToList();
            var totalAssets = (await multi.ReadAsync<TotalAssetDto>()).ToList();
            var warehouseAssets = (await multi.ReadAsync<WarehouseAssetDto>()).ToList();

            result.OwnershipAssets = ownershipAssets;
            result.TotalAssets = totalAssets;
            result.WarehouseAssets = warehouseAssets;

            return new Response<AssetDashboardResponseDto>(
                result,
                true,
                "Dashboard data fetched successfully."
            );
        }
        public async Task<Response<WarehousePendingRequestsSummaryDto>> GetWarehousePendingRequestsAsync(WarehousePendingRequestsDto request)
        {
            var result = new WarehousePendingRequestsSummaryDto();
            var user = _utilityService.GetUserById(_identityContext.UserId.ToString());
            if (UserHelper.IsBLM(user))
            {
                request.WarehouseId = _identityContext.WarehouseId;
            }

            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetWarehousePendingRequestsSummary",
                new
                {
                    request.WarehouseId,
                    request.FromDate,
                    request.ToDate
                },
                commandType: CommandType.StoredProcedure);

            var repairItems = (await multi.ReadAsync<RepairMaintenancePendingDto>()).ToList();
            var disposalItems = (await multi.ReadAsync<AssetDisposalPendingDto>()).ToList();
            var transferItems = (await multi.ReadAsync<TransferPendingDto>()).ToList();
            var amortizationItems = (await multi.ReadAsync<AmortizationPendingDto>()).ToList();

            result.RepairItems = repairItems;
            result.DisposalItems = disposalItems;
            result.TransferItems = transferItems;
            result.AmortizationItems = amortizationItems;

            return new Response<WarehousePendingRequestsSummaryDto>(
                result,
                true,
                "Dashboard data fetched successfully."
            );

        }

        
    }
}
