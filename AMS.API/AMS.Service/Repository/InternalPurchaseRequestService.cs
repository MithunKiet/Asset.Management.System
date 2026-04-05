using AMS.DataAccess.Data;
using AMS.Model.Dto.Request.InternalPurchaseRequest;
using AMS.Model.Dto.ViewDto.InternalPurchaseRequest;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using AMS.Service.IRepository;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace AMS.Service.Repository
{
    public class InternalPurchaseRequestService(ApplicationDbContext context, IConfiguration config, UtilityService utilityService, Notifications.InternalPurchaseRequestEmailNotifier iprEmailNotifier) : IInternalPurchaseRequestService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IConfiguration _config = config;
        private readonly UtilityService _utilityService = utilityService;
        private readonly Notifications.InternalPurchaseRequestEmailNotifier _iprEmailNotifier = iprEmailNotifier;

        public async Task<Response<InternalPurchaseRequestReqDto>> CreateUpdateAsync(InternalPurchaseRequestReqDto dto, string userId)
        {
            try
            {
                var user = await _utilityService.GetUserByIdAsync(userId);
                bool isCreate = dto.Id == 0;

                // Build table-valued parameter for supplier type IDs
                var supplierTypeTable = new DataTable();
                supplierTypeTable.Columns.Add("SupplierTypeMasterId", typeof(int));

                if (dto.SupplierTypeIds != null)
                {
                    foreach (var id in dto.SupplierTypeIds)
                    {
                        supplierTypeTable.Rows.Add(id);
                    }
                }

                var queryParameters = new DynamicParameters();
                queryParameters.Add("@Id", dto.Id, direction: ParameterDirection.InputOutput);
                queryParameters.Add("@DepartmentId", dto.DepartmentId);
                queryParameters.Add("@Description", dto.Description);
                queryParameters.Add("@Amount", dto.Amount);
                queryParameters.Add("@Remark1", dto.Remark1);
                queryParameters.Add("@Remark2", dto.Remark2);
                queryParameters.Add("@SupplierTypeIds", supplierTypeTable.AsTableValuedParameter("TTSupplierTypeIds"));
                queryParameters.Add("@CreatedBy", user.Id);
                queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

                using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
                {
                    await connection.OpenAsync();
                    await connection.ExecuteAsync(
                        sql: "SP_UpsertInternalPurchaseRequest",
                        param: queryParameters,
                        commandType: CommandType.StoredProcedure
                    );

                    dto.Id = queryParameters.Get<int>("@Id");
                    var status = queryParameters.Get<int>("@Status");
                    var message = queryParameters.Get<string>("@Message");

                    if (status == 1 && isCreate)
                    {
                        await _iprEmailNotifier.SendCreateNotificationAsync(dto.Id);
                    }

                    return new Response<InternalPurchaseRequestReqDto>(dto, status == 1, message: message);
                }
            }
            catch (Exception ex)
            {
                return new Response<InternalPurchaseRequestReqDto>(null, false, "Error: " + ex.Message);
            }
        }

        public async Task<PagedList<InternalPurchaseRequestViewDto>> RetrievePaginatedAsync(InternalPurchaseRequestParams iprParams)
        {
            iprParams.PageIndex = iprParams.PageIndex > 0 ? iprParams.PageIndex : 1;
            iprParams.PageSize = iprParams.PageSize > 0 ? iprParams.PageSize : 10;

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@PageIndex", iprParams.PageIndex - 1);
            queryParameters.Add("@PageSize", iprParams.PageSize);
            queryParameters.Add("@SortColumn", "Id");
            queryParameters.Add("@SortDirection", "DESC");
            queryParameters.Add("@FilterRequestCode", string.IsNullOrWhiteSpace(iprParams.RequestCode) ? null : iprParams.RequestCode);
            queryParameters.Add("@FilterDepartment", string.IsNullOrWhiteSpace(iprParams.Department) ? null : iprParams.Department);
            queryParameters.Add("@FilterStatus", string.IsNullOrWhiteSpace(iprParams.StatusName) ? null : iprParams.StatusName);
            queryParameters.Add("@FilterL1ApprovedBy", string.IsNullOrWhiteSpace(iprParams.L1ApprovedBy) ? null : iprParams.L1ApprovedBy);
            queryParameters.Add("@FilterL2ApprovedBy", string.IsNullOrWhiteSpace(iprParams.L2ApprovedBy) ? null : iprParams.L2ApprovedBy);
            queryParameters.Add("@FilterCreatedBy", string.IsNullOrWhiteSpace(iprParams.CreatedBy) ? null : iprParams.CreatedBy);

            var results = (await connection.QueryAsync<InternalPurchaseRequestViewDto>(
                sql: "SP_GetInternalPurchaseRequests",
                param: queryParameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            // Get total count for pagination
            var countParams = new DynamicParameters();
            countParams.Add("@FilterRequestCode", string.IsNullOrWhiteSpace(iprParams.RequestCode) ? null : iprParams.RequestCode);
            countParams.Add("@FilterDepartment", string.IsNullOrWhiteSpace(iprParams.Department) ? null : iprParams.Department);
            countParams.Add("@FilterStatus", string.IsNullOrWhiteSpace(iprParams.StatusName) ? null : iprParams.StatusName);
            countParams.Add("@FilterL1ApprovedBy", string.IsNullOrWhiteSpace(iprParams.L1ApprovedBy) ? null : iprParams.L1ApprovedBy);
            countParams.Add("@FilterL2ApprovedBy", string.IsNullOrWhiteSpace(iprParams.L2ApprovedBy) ? null : iprParams.L2ApprovedBy);
            countParams.Add("@FilterCreatedBy", string.IsNullOrWhiteSpace(iprParams.CreatedBy) ? null : iprParams.CreatedBy);

            var totalCount = await connection.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM V_InternalPurchaseRequests WHERE IsActive = 1 " +
                "AND (@FilterRequestCode IS NULL OR RequestCode LIKE '%' + @FilterRequestCode + '%') " +
                "AND (@FilterDepartment IS NULL OR Department LIKE '%' + @FilterDepartment + '%') " +
                "AND (@FilterStatus IS NULL OR StatusName LIKE '%' + @FilterStatus + '%') " +
                "AND (@FilterL1ApprovedBy IS NULL OR L1ApprovedByUser LIKE '%' + @FilterL1ApprovedBy + '%') " +
                "AND (@FilterL2ApprovedBy IS NULL OR L2ApprovedByUser LIKE '%' + @FilterL2ApprovedBy + '%') " +
                "AND (@FilterCreatedBy IS NULL OR CreatedByUser LIKE '%' + @FilterCreatedBy + '%')",
                countParams
            );

            return new PagedList<InternalPurchaseRequestViewDto>(results, totalCount, iprParams.PageIndex, iprParams.PageSize);
        }

        public async Task<Response<InternalPurchaseRequestReqDto>> DeleteAsync(int id, string userId)
        {
            try
            {
                var user = await _utilityService.GetUserByIdAsync(userId);

                var queryParameters = new DynamicParameters();
                queryParameters.Add("@Id", id);
                queryParameters.Add("@DeletedBy", user.Id);
                queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await connection.OpenAsync();

                await connection.ExecuteAsync(
                    sql: "SP_DeleteInternalPurchaseRequest",
                    param: queryParameters,
                    commandType: CommandType.StoredProcedure
                );

                var status = queryParameters.Get<int>("@Status");
                var message = queryParameters.Get<string>("@Message");

                return new Response<InternalPurchaseRequestReqDto>(null, status == 1, message: message);
            }
            catch (Exception ex)
            {
                return new Response<InternalPurchaseRequestReqDto>(null, false, "Error: " + ex.Message);
            }
        }

        public async Task<Response<string>> ApproveAsync(int id, string userId)
        {
            try
            {
                var user = await _utilityService.GetUserByIdAsync(userId);

                var queryParameters = new DynamicParameters();
                queryParameters.Add("@Id", id);
                queryParameters.Add("@UserId", user.Id);
                queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await connection.OpenAsync();

                await connection.ExecuteAsync(
                    sql: "SP_ApproveInternalPurchaseRequest",
                    param: queryParameters,
                    commandType: CommandType.StoredProcedure
                );

                var status = queryParameters.Get<int>("@Status");
                var message = queryParameters.Get<string>("@Message");

                if (status == 1)
                {
                    await _iprEmailNotifier.NotifyApprovalDecisionAsync(id);
                }

                return new Response<string>(null, status == 1, message: message);
            }
            catch (Exception ex)
            {
                return new Response<string>(null, false, "Error: " + ex.Message);
            }
        }

        public async Task<Response<string>> RejectAsync(int id, string userId, string? remark)
        {
            try
            {
                var user = await _utilityService.GetUserByIdAsync(userId);

                var queryParameters = new DynamicParameters();
                queryParameters.Add("@Id", id);
                queryParameters.Add("@UserId", user.Id);
                queryParameters.Add("@Remark", remark);
                queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await connection.OpenAsync();

                await connection.ExecuteAsync(
                    sql: "SP_RejectInternalPurchaseRequest",
                    param: queryParameters,
                    commandType: CommandType.StoredProcedure
                );

                var status = queryParameters.Get<int>("@Status");
                var message = queryParameters.Get<string>("@Message");

                if (status == 1)
                {
                    await _iprEmailNotifier.NotifyApprovalDecisionAsync(id);
                }

                return new Response<string>(null, status == 1, message: message);
            }
            catch (Exception ex)
            {
                return new Response<string>(null, false, "Error: " + ex.Message);
            }
        }

        public async Task<Response<List<ApprovalConfigDto>>> GetApprovalConfigAsync()
        {
            try
            {
                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await connection.OpenAsync();

                var configs = (await connection.QueryAsync<ApprovalConfigDto>(
                    "SELECT Id, ApprovalLevel, ApproverUserId, ApproverName FROM V_IPR_ApprovalConfig WHERE IsActive = 1 AND IsDeleted = 0 ORDER BY ApprovalLevel"
                )).ToList();

                return new Response<List<ApprovalConfigDto>>(configs, true, $"{configs.Count} approval level(s) found.");
            }
            catch (Exception ex)
            {
                return new Response<List<ApprovalConfigDto>>(null, false, "Error: " + ex.Message);
            }
        }
    }
}
