using AMS.DataAccess.Data;
using AMS.DataAccess.Functions;
using AMS.Model.Constants;
using AMS.Model.Dto;
using AMS.Model.Dto.Request.RaiseRequest;
using AMS.Model.Dto.ViewDto.Accessory;
using AMS.Model.Dto.ViewDto.RaiesRequest;
using AMS.Model.Entities.Views.RaiesRequest;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using AMS.Service.Helper;
using AMS.Service.IRepository;
using AMS.Service.Notifications;
using AutoMapper;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Data;

namespace AMS.Service.Repository
{


    public class RaiseRequestService(ApplicationDbContext context, IMapper mapper, IConfiguration config,
    UtilityService utilityService, ILogger<TransactionService> logger, IdentityContextDto identityContext, RaiseRequestEmailNotifier raiseRequestNotifier) : IRaiseRequestService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IMapper _mapper = mapper;
        private readonly IConfiguration _config = config;
        private readonly UtilityService _utilityService = utilityService;
        private readonly ILogger<TransactionService> _logger = logger;
        private readonly IdentityContextDto _identityContext = identityContext;
        private readonly RaiseRequestEmailNotifier _raiseRequestNotifier = raiseRequestNotifier;


        public async Task<Response<List<AssetAccessoriesRieseRequestDto>>> GetAssetAccessoriesForRieseRequestAsync()
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();
            var results = await connection.QueryAsync<AssetAccessoriesRieseRequestDto>(
                "SP_GetAssetAccessoriesForRaiseRequest", commandType: CommandType.StoredProcedure
            );
            var assetAccessoriesList = results.AsList(); // More efficient than ToList()
            return new Response<List<AssetAccessoriesRieseRequestDto>>(
                assetAccessoriesList,
                assetAccessoriesList.Count > 0, // More explicit than Any()
                "Data fetched successfully"
            );
        }
        public async Task<Response<List<ViewRaiesRequestDetailDto>>> GetRaiesRequestDetailsByHeaderId(int raiesRequestHeaderId)
        {
            var entities = await GetRequestDetailsByRoleAsync(raiesRequestHeaderId);
            var details = new List<ViewRaiesRequestDetailDto>();

            // Step 2: project to DTOs and resolve StatusId role-wise
            foreach (var d in entities)
            {
                details.Add(new ViewRaiesRequestDetailDto
                {
                    Id = d.Id,
                    RaiesRequestHeaderId = d.RaiesRequestHeaderId,
                    ItemType = d.ItemType,
                    AssetAccessoryId = d.AssetAccessoryId,
                    ItemName = d.ItemName,
                    Quantity = d.Quantity,

                    // Department Approval
                    DeptApproverId = d.DeptApproverId,
                    DeptStatusId = d.DeptStatusId,
                    DeptApprovalStatusName = d.DeptApprovalStatusName,
                    DeptRemark = d.DeptRemark,
                    DeptApprovedDate = d.DeptApprovedDate,

                    // IT Head Approval
                    ITHeadApproverId = d.ITHeadApproverId,
                    ITHeadStatusId = d.ITHeadStatusId,
                    ITHeadApprovalStatusName = d.ITHeadApprovalStatusName,
                    ITHeadRemark = d.ITHeadRemark,
                    ITHeadApprovedDate = d.ITHeadApprovedDate,

                    // Admin Approval
                    AdminApproverId = d.AdminApproverId,
                    AdminStatusId = d.AdminStatusId,
                    AdminApprovalStatusName = d.AdminApprovalStatusName,
                    AdminRemark = d.AdminRemark,
                    AdminApprovedDate = d.AdminApprovedDate,

                    // General
                    StatusId = await ResolveStatusIdByRoleAsync(d),
                    Remarks = d.Remarks,
                    IsActive = d.IsActive
                });
            }

            var message = details.Count != 0
                ? $"Number of item(s) found: {details.Count}"
                : "No items found.";

            return new Response<List<ViewRaiesRequestDetailDto>>(details, details.Any(), message);
        }
        private async Task<List<ViewRaiseRequestDetail>> GetRequestDetailsByRoleAsync(int raiesRequestHeaderId, CancellationToken ct = default)
        {
            // 🔹 1. Get current user with department info
            var user = await _utilityService
                .GetUserByIdAsync(_identityContext.UserId.ToString())
                .ConfigureAwait(false);

            var isInITDepartment = string.Equals(user?.DepartmentName, "IT", StringComparison.OrdinalIgnoreCase);

            // 🔹 2. Get request header (no tracking for performance)
            var header = await _context.RaiesRequestHeaders
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.Id == raiesRequestHeaderId, ct)
                .ConfigureAwait(false);

            if (header is null)
                return new List<ViewRaiseRequestDetail>(0); // no header → no details

            // 🔹 3. Check if same HOD (Department vs IT)
            var isSameHOD = header.DepartmentalApproverUserId == header.ITDepartmentHODUserId;

            // 🔹 4. Get role of current user
            var role = await DatabaseFunctions
                .GetUserPrimaryRoleAsync(_identityContext.UserId, ct)
                .ConfigureAwait(false);

            // 🔹 5. Base query (read-only, filtered by header)
            IQueryable<ViewRaiseRequestDetail> query = _context.V_RaiesRequestDetails
                .AsNoTracking()
                .Where(d => !d.IsDeleted && d.RaiesRequestHeaderId == raiesRequestHeaderId);

            // 🔹 6. Apply role-based filters
            switch (role)
            {
                case UserApprovalRole.ITDepartmentHead when !isSameHOD:
                    query = query.Where(d => d.DeptStatusId == 4); // only approved by Dept Head
                    break;

                    //case UserApprovalRole.SuperAdmin:
                    //    query = query.Where(d => d.ITHeadStatusId == 4); // only approved by IT Head
                    //    break;

                    // default → DepartmentHead or other roles: no extra filter
            }

            // 🔹 7. Execute query
            return await query.ToListAsync(ct).ConfigureAwait(false);
        }
        public async Task<int?> ResolveStatusIdByRoleAsync(ViewRaiseRequestDetail request)
        {
            var role = await DatabaseFunctions.GetUserPrimaryRoleAsync(_identityContext.UserId);
            return role switch
            {
                UserApprovalRole.DepartmentHead => request.DeptStatusId,
                UserApprovalRole.ITDepartmentHead => request.ITHeadStatusId,
                UserApprovalRole.SuperAdmin => request.AdminStatusId,
                _ => null
            };
        }


        #region Create Update Raise Request
        public async Task<Response<object>> RaiesRequestAsync(RaiesRequestDto request)
        {
            return request.Id == 0 ? await CreateRequestAsync(request) : await UpdateRequestAsync(request);
        }

        public async Task<Response<object>> CreateRequestAsync(RaiesRequestDto request)
        {

            var detailsTable = new DataTable();
            detailsTable.Columns.Add("Id", typeof(int));
            detailsTable.Columns.Add("StatusId", typeof(string));
            detailsTable.Columns.Add("ItemType", typeof(string));
            detailsTable.Columns.Add("Quantity", typeof(int));
            detailsTable.Columns.Add("Remarks", typeof(string));
            foreach (var detail in request.RaiesRequestDetailsDto)
            {
                detailsTable.Rows.Add(detail.Id, detail.StatusId, detail.ItemType, detail.Quantity, detail.Remarks);
            }
            bool hasAccessory = detailsTable.AsEnumerable().Any(r => r.Field<string>("ItemType")?.Equals("Accessory", StringComparison.OrdinalIgnoreCase) == true);
            if (hasAccessory)
            {
                var result = await ValidateRaiseRequestAccessoryCycleAsync(_identityContext.UserId, detailsTable);
                if (!result.IsSucceeded)
                {
                    return new Response<object>(
                        new
                        {
                            result.Data,
                            IsEligibleForRequest = result.Data.Count() == 0 ? true : false
                        },
                       result.IsSucceeded,
                       message: result.Message
                   );
                }
            }

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserId", _identityContext.UserId);
            queryParameters.Add("@RaiseRequestDetails", detailsTable.AsTableValuedParameter("TTRaiseRequestDetails"));
            queryParameters.Add("@RequestNumber", dbType: DbType.String, direction: ParameterDirection.Output, size: 50);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            List<PendingItem> pendingItems;

            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();

                var result = await connection.QueryAsync<PendingItem>(
                    sql: "SP_CreateRequest",
                    param: queryParameters,
                    commandType: CommandType.StoredProcedure);

                pendingItems = [.. result];
            }

            var requestNumber = queryParameters.Get<string>("@RequestNumber");
            var status = queryParameters.Get<int>("@Status");
            var message = queryParameters.Get<string>("@Message");
            if (status == 1)
            {
                await _raiseRequestNotifier.SendRaiseRequestAsync(requestNumber);
            }
            return new Response<object>(pendingItems, status == 1, message: message);
        }

        public async Task<Response<object>> UpdateRequestAsync(RaiesRequestDto request)
        {

            var role = await DatabaseFunctions.GetUserPrimaryRoleAsync(_identityContext.UserId);
            var detailsTable = new DataTable();
            detailsTable.Columns.Add("Id", typeof(int));
            detailsTable.Columns.Add("StatusId", typeof(int));
            detailsTable.Columns.Add("ItemType", typeof(string));
            detailsTable.Columns.Add("Quantity", typeof(int));
            detailsTable.Columns.Add("Remarks", typeof(string));

            foreach (var detail in request.RaiesRequestDetailsDto)
            {
                detailsTable.Rows.Add(detail.Id, detail.StatusId, detail.ItemType, detail.Quantity, detail.Remarks);
            }

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@RaiesRequestHeaderId", request.Id);
            queryParameters.Add("@UserId", _identityContext.UserId);
            queryParameters.Add("@RaiseRequestDetails", detailsTable.AsTableValuedParameter("TTRaiseRequestDetails"));
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            List<PendingItem> pendingItems;

            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();

                var result = await connection.QueryAsync<PendingItem>(
                    sql: "SP_UpdateRequest",
                    param: queryParameters,
                    commandType: CommandType.StoredProcedure);
                pendingItems = [.. result];
            }

            var status = queryParameters.Get<int>("@Status");
            var message = queryParameters.Get<string>("@Message");

            return new Response<object>(pendingItems, status == 1, message: message);
        }

        private async Task<Response<List<AccessoryReplacementCycleDto>>> ValidateRaiseRequestAccessoryCycleAsync(int userId, DataTable detailsTable)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@TargetUserId", userId);
            queryParameters.Add("@RaiseRequestDetails", detailsTable.AsTableValuedParameter("TTRaiseRequestDetails"));

            List<AccessoryReplacementCycleDto> items;
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();

                var result = await connection.QueryAsync<AccessoryReplacementCycleDto>(
                    sql: "SP_ValidateRaiseRequestAccessoryCycle",
                    param: queryParameters,
                    commandType: CommandType.StoredProcedure);
                items = [.. result];
            }
            // Build message dynamically
            var message = items.Count == 0
              ? "Success: All accessories are eligible for request."
              : "Request not permitted: One or more accessories are still within their replacement cycle.";

            return new Response<List<AccessoryReplacementCycleDto>>(items, items.Count == 0, message: message);
        }

        #endregion

        #region Update Request by Role




        public async Task<Response<string>> UpdateRequestByRoleAsync(RaiesRequestUpdateDto request)
        {
            var role = await DatabaseFunctions.GetUserPrimaryRoleAsync(_identityContext.UserId);

            // Map role to stored procedure
            var procedureName = role switch
            {
                UserApprovalRole.DepartmentHead => "SP_UpdateRequestByDepartmentHead",
                UserApprovalRole.ITDepartmentHead => "SP_UpdateRequestByITDepartmentHead",
                UserApprovalRole.SuperAdmin => "SP_UpdateRequestBySuperAdmin",
                _ => throw new UnauthorizedAccessException("User role is not authorized for request updates.")
            };

            return await ExecuteUpdateRequestAsync(request, procedureName);
        }

        private async Task<Response<string>> ExecuteUpdateRequestAsync(RaiesRequestUpdateDto request, string procedureName)
        {
            try
            {
                // 1. Convert details into TVP DataTable
                var detailsTable = new DataTable();
                detailsTable.Columns.Add("Id", typeof(int));
                detailsTable.Columns.Add("StatusId", typeof(int));
                detailsTable.Columns.Add("ItemType", typeof(string));
                detailsTable.Columns.Add("Quantity", typeof(int));
                detailsTable.Columns.Add("Remarks", typeof(string));

                foreach (var detail in request.RaiesRequestDetails)
                {
                    detailsTable.Rows.Add(detail.Id, detail.StatusId, detail.ItemType, detail.Quantity, detail.Remarks);
                }

                // 2. Build dynamic parameters
                var queryParameters = new DynamicParameters();
                queryParameters.Add("@RaiesRequestHeaderId", request.Id);
                queryParameters.Add("@StatusId", request.StatusId);
                queryParameters.Add("@Remarks", request.Remarks);
                queryParameters.Add("@UserId", _identityContext.UserId);
                queryParameters.Add("@RaiseRequestDetails", detailsTable.AsTableValuedParameter("TTRaiseRequestDetails"));
                queryParameters.Add("@RequestNumber", dbType: DbType.String, direction: ParameterDirection.Output, size: 50);
                queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);


                // 3. Execute stored procedure
                using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
                {
                    await connection.OpenAsync();
                    var result = await connection.QueryAsync<PendingItem>(
                        sql: procedureName,
                        param: queryParameters,
                        commandType: CommandType.StoredProcedure);

                }

                // 4. Read output params
                var requestNumber = queryParameters.Get<string>("@RequestNumber");
                var status = queryParameters.Get<int>("@Status");
                var message = queryParameters.Get<string>("@Message");
                if (status == 1)
                {
                    await _raiseRequestNotifier.NotifyApprovalDecisionAsync(requestNumber);
                }

                return new Response<string>(message, status == 1, message: message);
            }
            catch (Exception ex)
            {
                // Enterprise-level error wrap
                // Optionally: log exception to Serilog / AppInsights / SQL ErrorLog table
                return new Response<string>(
                    data: "Unexpected error",
                    succeeded: false,
                    message: $"Unexpected error during request update: {ex.Message}");
            }
        }



        public async Task<Response<string>> UpdateRequestByRoleV2Async(List<RequestItemStatusUpdateDto> raiesRequest)
        {
            var role = await DatabaseFunctions.GetUserPrimaryRoleAsync(_identityContext.UserId);

            // Map role to stored procedure
            var procedureName = role switch
            {
                UserApprovalRole.DepartmentHead => "SP_UpdateRequestByDepartmentHead",
                UserApprovalRole.ITDepartmentHead => "SP_UpdateRequestByITDepartmentHead",
                UserApprovalRole.SuperAdmin => "SP_UpdateRequestBySuperAdmin",
                _ => throw new UnauthorizedAccessException("User role is not authorized for request updates.")
            };

            return await ExecuteUpdateRequestV2Async(raiesRequest, procedureName);
        }
        //private async Task<Response<string>> ExecuteUpdateRequestV2Async(List<RequestItemStatusUpdateDto> raiesRequest, string procedureName)
        //{
        //    try
        //    {

        //        var result = new RaiesRequestUpdateDto
        //        {
        //            Id = raiesRequest.First().HeaderId,
        //            StatusId = raiesRequest.First().Status,
        //            Remarks = raiesRequest.First().Remark,

        //            RaiesRequestDetails = raiesRequest.Select(x => new RaiesRequestDetailsDto
        //            {
        //                Id = x.Id,
        //                StatusId = x.Status,
        //                ItemType = x.ItemType,
        //                Quantity = x.Quantity,
        //                Remarks = x.Remark
        //            }).ToList()
        //        };
        //        List<RaiesRequestUpdateDto> RaiesRequestUpdateDto = [];


        //        // 1. Convert details into TVP DataTable
        //        var detailsTable = new DataTable();
        //        detailsTable.Columns.Add("Id", typeof(int));
        //        detailsTable.Columns.Add("StatusId", typeof(int));
        //        detailsTable.Columns.Add("ItemType", typeof(string));
        //        detailsTable.Columns.Add("Quantity", typeof(int));
        //        detailsTable.Columns.Add("Remarks", typeof(string));

        //        foreach (var detail in request.RaiesRequestDetails)
        //        {
        //            detailsTable.Rows.Add(detail.Id, detail.StatusId, detail.ItemType, detail.Quantity, detail.Remarks);
        //        }

        //        // 2. Build dynamic parameters
        //        var queryParameters = new DynamicParameters();
        //        queryParameters.Add("@RaiesRequestHeaderId", request.Id);
        //        queryParameters.Add("@StatusId", request.StatusId);
        //        queryParameters.Add("@Remarks", request.Remarks);
        //        queryParameters.Add("@UserId", _identityContext.UserId);
        //        queryParameters.Add("@RaiseRequestDetails", detailsTable.AsTableValuedParameter("TTRaiseRequestDetails"));
        //        queryParameters.Add("@RequestNumber", dbType: DbType.String, direction: ParameterDirection.Output, size: 50);
        //        queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
        //        queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);


        //        // 3. Execute stored procedure
        //        using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
        //        {
        //            await connection.OpenAsync();
        //            var result = await connection.QueryAsync<PendingItem>(
        //                sql: procedureName,
        //                param: queryParameters,
        //                commandType: CommandType.StoredProcedure);

        //        }

        //        // 4. Read output params
        //        var requestNumber = queryParameters.Get<string>("@RequestNumber");
        //        var status = queryParameters.Get<int>("@Status");
        //        var message = queryParameters.Get<string>("@Message");
        //        if (status == 1)
        //        {
        //            await _raiseRequestNotifier.NotifyApprovalDecisionAsync(requestNumber);
        //        }

        //        return new Response<string>(message, status == 1, message: message);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Enterprise-level error wrap
        //        // Optionally: log exception to Serilog / AppInsights / SQL ErrorLog table
        //        return new Response<string>(
        //            data: "Unexpected error",
        //            succeeded: false,
        //            message: $"Unexpected error during request update: {ex.Message}");
        //    }
        //}
        private async Task<Response<string>> ExecuteUpdateRequestV2Async(List<RequestItemStatusUpdateDto> raiesRequest, string procedureName)
        {
            try
            {
                if (raiesRequest == null || !raiesRequest.Any())
                {
                    _logger.LogWarning("ExecuteUpdateRequestV2Async called with empty request list");
                    return new Response<string>("Request list is empty", false);
                }

                // 1️⃣ Convert List<RequestItemStatusUpdateDto> → List<RaiesRequestUpdateDto>
                var requests = raiesRequest
                    .GroupBy(x => x.HeaderId)
                    .Select(group =>
                    {
                        var first = group.First();
                        return new RaiesRequestUpdateDto
                        {
                            Id = first.HeaderId,
                            StatusId = first.Status,
                            Remarks = first.Remark,
                            RaiesRequestDetails = group.Select(x => new RaiesRequestDetailsDto
                            {
                                Id = x.Id,
                                StatusId = x.Status,
                                ItemType = x.ItemType,
                                Quantity = x.Quantity,
                                Remarks = x.Remark
                            }).ToList()
                        };
                    })
                    .ToList();

                _logger.LogInformation("Processing {Count} raise request header(s)", requests.Count);

                using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
                await connection.OpenAsync();

                var messages = new List<string>();
                var successfulRequestNumbers = new List<string>();
                var failedRequests = new List<(int HeaderId, string Message)>();
                int successCount = 0;

                // 2️⃣ Loop through each request (stored procedures handle their own transactions)
                foreach (var request in requests)
                {
                    try
                    {
                        var detailsTable = CreateRequestDetailsTable(request.RaiesRequestDetails);

                        var queryParameters = new DynamicParameters();
                        queryParameters.Add("@RaiesRequestHeaderId", request.Id);
                        queryParameters.Add("@StatusId", request.StatusId);
                        queryParameters.Add("@Remarks", request.Remarks);
                        queryParameters.Add("@UserId", _identityContext.UserId);
                        queryParameters.Add("@RaiseRequestDetails", detailsTable.AsTableValuedParameter("TTRaiseRequestDetails"));
                        queryParameters.Add("@RequestNumber", dbType: DbType.String, direction: ParameterDirection.Output, size: 50);
                        queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
                        queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

                        // Execute SP (no transaction parameter - SPs manage their own transactions)
                        await connection.ExecuteAsync(procedureName, queryParameters, commandType: CommandType.StoredProcedure);

                        // Output parameters
                        var requestNumber = queryParameters.Get<string>("@RequestNumber");
                        var status = queryParameters.Get<int>("@Status");
                        var message = queryParameters.Get<string>("@Message");

                        if (status == 1)
                        {
                            successCount++;
                            successfulRequestNumbers.Add(requestNumber);
                            messages.Add($"Request {requestNumber}: {message}");
                        }
                        else
                        {
                            failedRequests.Add((request.Id, message));
                            messages.Add($"Request {requestNumber ?? request.Id.ToString()}: {message}");
                            _logger.LogWarning("Request {HeaderId} failed: {Message}", request.Id, message);
                        }
                    }
                    catch (Exception ex)
                    {
                        failedRequests.Add((request.Id, ex.Message));
                        messages.Add($"Request {request.Id}: Error - {ex.Message}");
                        _logger.LogError(ex, "Error processing request header {HeaderId}", request.Id);
                    }
                }

                _logger.LogInformation("Processed {SuccessCount} of {TotalCount} request(s) successfully", successCount, requests.Count);

                // 3️⃣ Send notifications for successful requests (within the same scope)
                if (successfulRequestNumbers.Count != 0)
                {
                    foreach (var requestNumber in successfulRequestNumbers)
                    {
                        try
                        {
                            await _raiseRequestNotifier.NotifyApprovalDecisionAsync(requestNumber);
                        }
                        catch (Exception ex)
                        {
                            // Log but don't fail the entire operation due to notification failure
                            _logger.LogError(ex, "Failed to send notification for request {RequestNumber}", requestNumber);
                        }
                    }
                }

                // 4️⃣ Return aggregated results
                var finalMessage = string.Join("; ", messages);
                var allSucceeded = failedRequests.Count == 0;

                if (!allSucceeded)
                {
                    var failedMessage = $"{failedRequests.Count} of {requests.Count} request(s) failed: {finalMessage}";
                    _logger.LogWarning(failedMessage);
                    return new Response<string>(
                        data: finalMessage,
                        succeeded: false,
                        message: failedMessage);
                }

                return new Response<string>(
                    data: finalMessage,
                    succeeded: true,
                    message: $"Successfully processed {successCount} request(s). {finalMessage}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in ExecuteUpdateRequestV2Async");
                return new Response<string>(
                    data: "Unexpected error",
                    succeeded: false,
                    message: $"Unexpected error during request update: {ex.Message}");
            }
        }

        private static DataTable CreateRequestDetailsTable(List<RaiesRequestDetailsDto> details)
        {
            var detailsTable = new DataTable();
            detailsTable.Columns.Add("Id", typeof(int));
            detailsTable.Columns.Add("StatusId", typeof(int));
            detailsTable.Columns.Add("ItemType", typeof(int));
            detailsTable.Columns.Add("Quantity", typeof(int));
            detailsTable.Columns.Add("Remarks", typeof(string));

            foreach (var detail in details)
            {
                detailsTable.Rows.Add(
                    detail.Id,
                    detail.StatusId,
                    (int)detail.ItemType,
                    detail.Quantity,
                    detail.Remarks ?? string.Empty
                );
            }

            return detailsTable;
        }
        #endregion

        public async Task<PagedList<RaiesRequestHeaderDto>> RetrievePaginatedRaiseRequestAsync(RaiesRequestHeaderParam @params)
        {
            // Validate and get user
            var user = await _utilityService.GetUserByIdAsync(_identityContext.UserId.ToString())
                ?? throw new ArgumentException("User not found", nameof(_identityContext.UserId));

            // Ensure valid pagination parameters
            @params.PageIndex = Math.Max(@params.PageIndex, 1);
            @params.PageSize = Math.Max(@params.PageSize, 50);

            var query = BuildRaiesRequestHeadersQuery(@params, user);

            // Apply dynamic sorting efficiently
            query = QueryFilterHelper.ApplySorting(query, @params.Sort);

            return await PagedList<RaiesRequestHeaderDto>.CreateAsync(
                query,
                @params.PageIndex,
                @params.PageSize);
        }
        private IQueryable<RaiesRequestHeaderDto> BuildRaiesRequestHeadersQuery(RaiesRequestHeaderParam param, UserDetailDto user)
        {
            var query = _context.V_RaiesRequestHeaders
                .AsNoTracking()
                .Where(r => !r.IsDeleted);

            // Text-based filters (case-insensitive)
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.RequestNumber, param.RequestNumber);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.DepartmentHOD, param.DepartmentHOD);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.DepartmentalApprovalStatus, param.DepartmentalApprovalStatus);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.ITHOD, param.ITHOD);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.ITDepartmentHODApprovalStatus, param.ITDepartmentHODApprovalStatus);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.DepartmentName, param.DepartmentName);

            // Numeric ID as string filter
            query = QueryFilterHelper.ApplyIdAsStringFilter(query, r => r.DepartmentId, param.DepartmentName);
            query = QueryFilterHelper.ApplyIdAsStringFilter(query, r => r.OrganizationId, param.Organization);

            // Boolean filter

            query = query.Where(r => r.IsActive == param.IsActive);

            // Role-based access control
            //if (!user.Roles.Contains("SystemAdmin"))
            //{
            //    query = query.Where(r => r.OrganizationId == user.OrganizationId);
            //}
            //if (!user.Roles.Contains("SuperAdmin") && !user.Roles.Contains("SystemAdmin"))
            //{
            //    query = query.Where(r => r.DepartmentId == user.DepartmentId);
            //}
            //if (user.Roles.Contains("BasicUser"))
            //{
            query = query.Where(r => r.CreatedBy == user.Id);
            //}


            query = query.OrderByDescending(r => r.Id);
            var sqlQuery = query.ToQueryString();
            Console.WriteLine(sqlQuery);
            // Projection to DTO using AutoMapper
            return _mapper.ProjectTo<RaiesRequestHeaderDto>(query);
        }

        #region Get Pending User Raies Request Headers
        public async Task<Response<List<RaiseRequestItemDto>>> GetRaiseRequestHeadersByRoleAsync(RaiseRequestHeaderQuery headerQuery)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserId", _identityContext.UserId);
            queryParameters.Add("@DepartmentId", headerQuery.DepartmentId);
            queryParameters.Add("@StatusId", headerQuery.StatusId);
            queryParameters.Add("@SearchText", headerQuery.SearchText);
            queryParameters.Add("@fromDate", headerQuery.FromDate.HasValue == true ? headerQuery.FromDate.Value.Date : (object)DBNull.Value);
            queryParameters.Add("@toDate", headerQuery.ToDate.HasValue == true ? headerQuery.ToDate.Value.Date : (object)DBNull.Value);
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();
            var results = await connection.QueryAsync<RaiseRequestItemDto>(sql:
                "SP_GetRaiseRequestHeadersByRole", param: queryParameters, commandType: CommandType.StoredProcedure
            );
            var assetAccessoriesList = results.AsList(); // More efficient than ToList()
            return new Response<List<RaiseRequestItemDto>>(
                assetAccessoriesList,
                assetAccessoriesList.Count > 0, // More explicit than Any()
                "Data fetched successfully"
            );
        }
        #endregion

        #region Get Pending User Raies Request Headers
        public async Task<Response<List<ViewRaiseRequestHeader>>> GetPendingRaiseRequestHeadersByRoleAsync()
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserId", _identityContext.UserId);
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();
            var results = await connection.QueryAsync<ViewRaiseRequestHeader>(sql:
                "SP_GetPendingRaiseRequestHeadersByRole", param: queryParameters, commandType: CommandType.StoredProcedure
            );
            var assetAccessoriesList = results.AsList(); // More efficient than ToList()
            return new Response<List<ViewRaiseRequestHeader>>(
                assetAccessoriesList,
                assetAccessoriesList.Count > 0, // More explicit than Any()
                "Data fetched successfully"
            );
        }
        #endregion

        #region Get All User Raies Request Headers

        public async Task<PagedList<RaiesRequestHeaderDto>> GetUserRaiseRequestHeadersPagedAsync(RaiesRequestHeaderParam @params, string userId)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserId", userId);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            var results = await connection.QueryAsync<RaiesRequestHeaderDto>(
                sql: "SP_GetUserRaiesRequestHeaders",
                param: queryParameters,
                commandType: CommandType.StoredProcedure
            );

            var assetAccessoriesList = results.AsQueryable(); // No need for AsList first

            var user = await _utilityService.GetUserByIdAsync(userId)
                ?? throw new ArgumentException("User not found", nameof(userId));

            assetAccessoriesList = FilterUserRaiseRequestHeaders(assetAccessoriesList, @params, user);

            assetAccessoriesList = QueryFilterHelper.ApplySorting(assetAccessoriesList, @params.Sort);

            return await PagedList<RaiesRequestHeaderDto>.Create(
                assetAccessoriesList,
                @params.PageIndex,
                @params.PageSize);
        }

        private IQueryable<RaiesRequestHeaderDto> FilterUserRaiseRequestHeaders(IQueryable<RaiesRequestHeaderDto> query, RaiesRequestHeaderParam param, UserDetailDto user)
        {
            var filtered = query.Where(r => !r.IsDeleted);

            // Apply text filters
            filtered = QueryFilterHelper.ApplyTextFilter(filtered, r => r.RequestNumber, param.RequestNumber);
            filtered = QueryFilterHelper.ApplyTextFilter(filtered, r => r.DepartmentHOD, param.DepartmentHOD);
            filtered = QueryFilterHelper.ApplyTextFilter(filtered, r => r.DepartmentalApprovalStatus, param.DepartmentalApprovalStatus);
            filtered = QueryFilterHelper.ApplyTextFilter(filtered, r => r.ITHOD, param.ITHOD);
            filtered = QueryFilterHelper.ApplyTextFilter(filtered, r => r.ITDepartmentHODApprovalStatus, param.ITDepartmentHODApprovalStatus);
            filtered = QueryFilterHelper.ApplyTextFilter(filtered, r => r.DepartmentName, param.DepartmentName);

            // Apply numeric filters
            if (int.TryParse(param.DepartmentName, out var departmentId))
            {
                filtered = filtered.Where(r => r.DepartmentId == departmentId);
            }

            if (int.TryParse(param.Organization, out var organizationId))
            {
                filtered = filtered.Where(r => r.OrganizationId == organizationId);
            }

            // Boolean filter
            if (param.IsActive)
            {
                filtered = filtered.Where(r => r.IsActive == param.IsActive);
            }



            return filtered;
        }

        #endregion


        public async Task<Response<object>> DeleteRaiesRequestAsync(int id)
        {
            var inventory = await _context.RaiesRequestHeaders.Where(r => r.Id == id).FirstOrDefaultAsync();
            if (inventory == null)
            {
                return new Response<object>(null, false, message: "No request found.");
            }
            inventory.IsActive = false;
            inventory.IsDeleted = true;
            inventory.DeletedBy = _identityContext.UserId;
            inventory.DeletedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new Response<object>(null, true, message: "Request deleted successfully.");
        }


    }
}
