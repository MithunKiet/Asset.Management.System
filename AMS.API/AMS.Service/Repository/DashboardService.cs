using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.Asset;
using AMS.Model.Dto.Dashboard.Admin;
using AMS.Model.Dto.Dashboard.User;
using AMS.Model.Dto.Request.Asset;
using AMS.Model.Dto.Request.RaiseRequest;
using AMS.Model.Dto.ViewDto.Asset;
using AMS.Model.Entities.Views.Asset;
using AMS.Model.Entities.Views.RaiesRequest;
using AMS.Model.Response;
using AMS.Service.IRepository;
using AutoMapper;
using Dapper;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.InkML;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace AMS.Service.Repository
{
    public class DashboardService(ILogger<DashboardService> logger, IConfiguration config, UtilityService utilityService,
        IMapper mapper, IdentityContextDto identityContext, ApplicationDbContext context) : IDashboardService
    {

        private readonly ILogger<DashboardService> _logger = logger;
        private readonly IConfiguration _config = config;
        private readonly UtilityService _utilityService = utilityService;
        private readonly IdentityContextDto _identityContext = identityContext;
        private readonly ApplicationDbContext _context = context;
        private readonly IMapper _mapper = mapper;

        public async Task<Response<List<HODDashboardDto>>> GetHODAssetDashboard(int userId)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserId", userId);
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();
            var results = await connection.QueryAsync<HODDashboardDto>(sql:
                "SP_GetHODAssetDashboard", param: queryParameters, commandType: CommandType.StoredProcedure
            );
            var assetAccessoriesList = results.AsList(); // More efficient than ToList()
            return new Response<List<HODDashboardDto>>(
                assetAccessoriesList,
                assetAccessoriesList.Count > 0, // More explicit than Any()
                "Data fetched successfully"
            );
        }



        public async Task<Response<List<AssetProcurementYearlySummaryDto>>> GetAssetProcurementYearlySummaryAsync(int financialYear)
        {
            var userDepartmentId = await _context.V_AspNetUsers
                .Where(u => u.Id == _identityContext.UserId)
                .Select(s => s.DepartmentId)
                .FirstOrDefaultAsync();
            // Step 1: Fetch data from the SQL View (entity mapped to view)
            var viewResults = await _context.Set<AssetProcurementYearlySummaryView>()
                .FromSqlRaw(@"
            SELECT 
                AssetId,
                AssetName,
                FinancialYear,
                DepartmentId,
                DepartmentName,
                PlannedQty,
                BalanceQty,
                AllocatedQty
            FROM V_AssetProcurementYearlySummary
            WHERE FinancialYear = {0} AND DepartmentId={1}", financialYear, userDepartmentId)
                .ToListAsync();

            // Step 2: Map View → DTO
            var dtoList = _mapper.Map<List<AssetProcurementYearlySummaryDto>>(viewResults);

            // Step 3: Return Response wrapper
            return new Response<List<AssetProcurementYearlySummaryDto>>(
                dtoList,
                dtoList.Count > 0,
                "Data fetched successfully"
            );
        }

        public async Task<Response<List<AssetProcurementSummaryDto>>> GetAssetProcurementSummaryAsync(AssetProcurementSummaryRequestDto requestDto)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@DepartmentId", _identityContext.DepartmentId, DbType.Int32);
            parameters.Add("@FromYear", requestDto.FromYear, DbType.Int32);
            parameters.Add("@ToYear", requestDto.ToYear, DbType.Int32);

            await using var connection =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            await connection.OpenAsync();

            var result = await connection.QueryAsync<AssetProcurementSummaryDto>(
                "SP_GetAssetProcurementSummary",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            var list = result?.ToList() ?? new List<AssetProcurementSummaryDto>();

            return new Response<List<AssetProcurementSummaryDto>>(
                list,
                list.Any(),
                list.Any() ? "Data fetched successfully" : "No data found"
            );
        }



        public async Task<Response<List<AdminDashboardDto>>> GetAdminDashboardSummaryAsync(AdminDashboardDto adminDashboardDto)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@OrganizationId", adminDashboardDto.OrgansationId);
            queryParameters.Add("@DepartmentId", adminDashboardDto.DepartmentId);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();
            var results = await connection.QueryAsync<AdminDashboardDto>(sql:
                "SP_GetDashboardSummary_Admin", param: queryParameters, commandType: CommandType.StoredProcedure
            );
            var admindashboardList = results.AsList(); // More efficient than ToList()
            return new Response<List<AdminDashboardDto>>(
                admindashboardList,
                admindashboardList.Count > 0, // More explicit than Any()
                "Data fetched successfully"
            );
        }

        public async Task<Response<UserDashboardDto>> GetUserDashboardSummary()
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            var parameters = new DynamicParameters();
            parameters.Add("@UserId", _identityContext.UserId);

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetUserOverallDashboardSummary",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            // Read Summary (Result Set 1)
            var summary = multi.Read<SummaryDto>().FirstOrDefault();

            // Read Laptop List (Result Set 2)
            var laptops = multi.Read<LaptopDto>().ToList();

            // Read Accessories List (Result Set 3)
            var accessories = multi.Read<AccessoryDto>().ToList();

            // Read Datacard List (Result Set 4)
            var datacards = multi.Read<DatacardDto>().ToList();

            // Read Software List (Result Set 5)
            var softwares = multi.Read<SoftwareDto>().ToList();

            var finalResponse = new UserDashboardDto
            {
                Summary = summary ?? new SummaryDto(),
                Laptops = laptops,
                Accessories = accessories,
                Datacards = datacards,
                Softwares = softwares
            };

            return new Response<UserDashboardDto>(
                finalResponse,
                finalResponse != null,
                "Dashboard summary loaded successfully"
            );
        }



    }
}
