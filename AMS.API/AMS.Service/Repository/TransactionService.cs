using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.Asset;
using AMS.Model.Dto.Request;
using AMS.Model.Dto.Request.Accessories;
using AMS.Model.Dto.Request.Asset;
using AMS.Model.Dto.Request.Datacard;
using AMS.Model.Dto.Request.RaiseRequest;
using AMS.Model.Dto.Request.Transfer;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Dto.ViewDto.Accessory;
using AMS.Model.Dto.ViewDto.Asset;
using AMS.Model.Dto.ViewDto.Asset.AssetAcknowledge;
using AMS.Model.Dto.ViewDto.Datacard;
using AMS.Model.Dto.ViewDto.PurchaseOrderView;
using AMS.Model.Dto.ViewDto.Transaction;
using AMS.Model.Entities.PurchaseOrder;
using AMS.Model.Entities.Views.Accessories;
using AMS.Model.Entities.Views.Asset;
using AMS.Model.Enums;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using AMS.Service.Helper;
using AMS.Service.Helper.resource;
using AMS.Service.IRepository;
using AutoMapper;
 
using Dapper;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using OfficeOpenXml;
using OfficeOpenXml.Style;
 
using System.Data;
using System.IO.Packaging;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Web;
using ZXing;


namespace AMS.Service.Repository
{
    public class TransactionService(ApplicationDbContext context, IMapper mapper, IConfiguration config,
        UtilityService utilityService, ILogger<TransactionService> logger, IAppSettingService appSettings, IMailNotifyService mailService,
        IInventoryService inventoryService, IdentityContextDto identityContext) : ITransactionService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IMapper _mapper = mapper;
        private readonly IConfiguration _config = config;
        private readonly UtilityService _utilityService = utilityService;
        private readonly ILogger<TransactionService> _logger = logger;
        private readonly IAppSettingService _appSettings = appSettings;
        private readonly IMailNotifyService _mailService = mailService;
        private readonly IInventoryService _inventoryService = inventoryService;
        private readonly IdentityContextDto _identityContext = identityContext;



        #region User Asset Allocation
        public async Task<Response<AssetAllocationRequestDto>> UserAssetAllocationAsync(AssetAllocationRequestDto requestDto)
        {
            var result = await ExecuteUserAssetAllocationSP(requestDto);

            if (requestDto.HasAcknowledgement && result.IsSucceeded)
            {
                await SendAcknowledgementEmailsAsync(requestDto);
            }
            return result;
        }

        private async Task<Response<AssetAllocationRequestDto>> ExecuteUserAssetAllocationSP(AssetAllocationRequestDto requestDto)
        {
            int status = 0;
            string message = string.Empty;
            _logger.LogInformation("Executing SP_UserAssetAllocation with request: {@RequestDto}", requestDto);

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserAssetTransactionId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            queryParameters.Add("@AssetInventoryId", requestDto.AssetId);
            queryParameters.Add("@TargetUserId", requestDto.UserId);
            queryParameters.Add("@AssignedDate", requestDto.AssignedDate);
            queryParameters.Add("@IsDataCardEligible", requestDto.IsDataCardEligible);
            queryParameters.Add("@PreviousSerialNumber", requestDto.PreviousSerialNumber.Trim());
            queryParameters.Add("@JustificationCriteriaId", requestDto.JustificationCriteriaId);
            queryParameters.Add("@AssetAgeId", requestDto.AssetAgeId);
            queryParameters.Add("@Remarks", requestDto.Remarks);
            queryParameters.Add("@HasAcknowledgement", requestDto.HasAcknowledgement);
            queryParameters.Add("@CSVAccessoriesIds", string.Join(",", requestDto.AccessoriesIds));
            queryParameters.Add("@CSVSoftwareIds", string.Join(",", requestDto.SoftwareIds));
            queryParameters.Add("@CreatedBy", requestDto.CreatedBy);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();
            await connection.ExecuteAsync("SP_UserAssetAllocation", queryParameters, commandType: CommandType.StoredProcedure);

            status = queryParameters.Get<int>("Status");
            message = queryParameters.Get<string>("Message");
            requestDto.Id = queryParameters.Get<int>("UserAssetTransactionId");

            return new Response<AssetAllocationRequestDto>(requestDto, status == 1, message);
        }

        private async Task SendAcknowledgementEmailsAsync(AssetAllocationRequestDto requestDto)
        {
            var dtDetails = await GetAllocationUserEmails(requestDto);
            var assetDetails = await _context.V_AssetInventories
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == requestDto.AssetId);

            var user = await _context.V_AspNetUsers
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == requestDto.UserId);

            var allocationDate = await _context.V_UserAssetTransactions
                .AsNoTracking()
                .Where(x => x.Id == requestDto.Id)
                .Select(x => x.TransactionTimestamp)
                .FirstOrDefaultAsync();

            var assetInventory = await _inventoryService.GetAssetInventoryBySerialNumberAsync(assetDetails.SerialNumber);

            string approvalPath = LocalizationService.GetLocalizedString("assetAllocationApprovalPath");

            bool? isNotificationEnabled = await _appSettings.GetSettingValueAsync(
                "MailNotification",
                user.OrganizationId?.ToString(),
                user.DepartmentId?.ToString()
            );

            //if (!isNotificationEnabled.GetValueOrDefault())
            //    return;

            foreach (DataRow row in dtDetails.Rows)
            {
                int approverId = Convert.ToInt32(row["Id"]);
                string approverName = row["ApproverName"]?.ToString();
                string email = row["UserName"]?.ToString();

                string encryptedPayload = $"{requestDto.Id}#{assetDetails.SerialNumber}#{approverId}";
                string encryptedText = AesEncryption.Encrypt(encryptedPayload);
                string encodedText = HttpUtility.UrlEncode(encryptedText);

                // Use a fixed frontend acknowledgement URL for all environments as requested.
                // This will direct users to the SPA route that handles acknowledgements.

                string approvalUrl = $"{requestDto.Referer}{approvalPath}{encodedText}";
                string acknowledgementLinkUrl = $"{requestDto.Referer}{LocalizationService.GetLocalizedString("viewacknowledgement")}";

                string emailBody = await BuildEmailBodyAsync(assetDetails, user, allocationDate, approverName, approvalUrl, acknowledgementLinkUrl);

                var mailRequest = new MailRequestDto
                {
                    ToEmail = email,
                    BodyHtml = emailBody,
                    Subject = $"Approval Required: Asset Allocation for {user.FirstName} {user.LastName} [{user.EmployeeCode}]"
                };

                await _mailService.SendEmailAsync(mailRequest);
            }
        }

        private async Task<string> BuildEmailBodyAsync(ViewAssetInventory asset, ViewAspNetUsersDto user, DateTime allocationDate, string approverName, string infoUrl, string acknowledgementLinkUrl)
        {
            string body;
            using (var reader = new StreamReader("./EmailTemplates/AllocationAcknowledgement.html"))
            {
                body = await reader.ReadToEndAsync();
            }

            return body
                .Replace("[AssetType]", asset.Asset)
                .Replace("[SerialNumber]", asset.SerialNumber)
                .Replace("[Location]", user.LocationName)
                .Replace("[AllocationDate]", allocationDate.ToString("dd-MMM-yyyy HH:mm:ss"))
                .Replace("[EmployeeName]", $"{user.FirstName} {user.LastName} [{user.EmployeeCode}]")
                .Replace("[ApproverName]", approverName)
                .Replace("[AcknowledgementLink]", infoUrl)
                .Replace("[AcknowledgementLinkUrl]", acknowledgementLinkUrl)
                ;
        }

        private async Task<DataTable> GetAllocationUserEmails(AssetAllocationRequestDto requestDto)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserAssetTransactionId", requestDto.Id);
            queryParameters.Add("@AssetInventoryId", requestDto.AssetId);
            queryParameters.Add("@TargetUserId", requestDto.UserId);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            using var reader = await connection.ExecuteReaderAsync("SP_RetrieveAllocationUserEmails", queryParameters, commandType: CommandType.StoredProcedure);
            var dt = new DataTable();
            dt.Load(reader);
            return dt;
        }

        public async Task<Response<AssetAcknowledgmentStatusRequestDto>> AssetAcknowledgmentSubmitStatusAsync(AssetAcknowledgmentStatusRequestDto requestDto)
        {
            int status = 0;
            string message = string.Empty;

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserAssetTransactionId", requestDto.UserAssetTransactionId);
            queryParameters.Add("@SerialNumber", requestDto.SerialNumber);
            queryParameters.Add("@UserId", requestDto.TargetUserId);
            queryParameters.Add("@Remarks", requestDto.Remarks);
            queryParameters.Add("@StatusType", requestDto.Status);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@IsSuccess", dbType: DbType.Int32, direction: ParameterDirection.Output);


            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();
            await connection.ExecuteAsync("SP_SubmitAssetAcknowledgmentStatus", queryParameters, commandType: CommandType.StoredProcedure);

            status = queryParameters.Get<int>("IsSuccess");
            message = queryParameters.Get<string>("Message");


            return new Response<AssetAcknowledgmentStatusRequestDto>(requestDto, status == 1, message);
        }


        public async Task<Response<List<AssetAcknowledgmentStatusRequestDto>>> AssetAcknowledgmentSubmitStatusBulkAsync(List<AssetAcknowledgmentStatusRequestDto> requestDtos)
        {
            var failures = new List<string>();

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            foreach (var dto in requestDtos)
            {
                var queryParameters = new DynamicParameters();
                queryParameters.Add("@UserAssetTransactionId", dto.UserAssetTransactionId);
                queryParameters.Add("@SerialNumber", dto.SerialNumber);
                queryParameters.Add("@UserId", _identityContext.UserId);
                queryParameters.Add("@Remarks", dto.Remarks);
                queryParameters.Add("@StatusType", dto.Status);
                queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
                queryParameters.Add("@IsSuccess", dbType: DbType.Int32, direction: ParameterDirection.Output);

                await connection.ExecuteAsync("SP_SubmitAssetAcknowledgmentStatus", queryParameters, commandType: CommandType.StoredProcedure);

                var isSuccess = queryParameters.Get<int>("IsSuccess");
                var msg = queryParameters.Get<string>("Message");
                if (isSuccess != 1)
                {
                    failures.Add($"Id:{dto.UserAssetTransactionId} - {msg}");
                }
            }

            var success = failures.Count == 0;
            var message = success ? "Bulk acknowledgment submitted successfully." : $"Some items failed: {string.Join("; ", failures)}";

            return new Response<List<AssetAcknowledgmentStatusRequestDto>>(requestDtos, success, message);
        }


        public async Task<Response<List<AssetAcknowledgementDto>>> GetAcknowledgedAssetsAsync(AcknowledgedAssetQueryDto queryDto)
        {

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var parameters = new DynamicParameters();
            parameters.Add("@LoggedUserId", _identityContext.UserId);
            parameters.Add("@DepartmentId", queryDto.DepartmentId);
            parameters.Add("@StatusId", queryDto.StatusId);
            parameters.Add("@SearchText", queryDto.SearchText);
            parameters.Add("@FromDate", queryDto.FromDate);
            parameters.Add("@ToDate", queryDto.ToDate);

            var result = (await connection.QueryAsync<AssetAcknowledgementDto>(
                "SP_GetAcknowledgedAssets",
                parameters,
                commandType: CommandType.StoredProcedure
            )).ToList();

            return new Response<List<AssetAcknowledgementDto>>(result, result.Count > 1, "Data fetched successfully");

        }

        public async Task<string> GetApproverRoleAsync()
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            string query = "SELECT dbo.fn_GetApproverRole(@UserId)";

            var role = await connection.ExecuteScalarAsync<string>(
                query,
                new { UserId = _identityContext.UserId }
            );

            return role;

        }





        #endregion

        public async Task<Response<object>> UserAccessoryAllocationAsync(AccessoryAllocationRequestDto requestDto)
        {
            var validationResult = await CheckAccessoryReplacementCycleAsync(requestDto);
            if (!validationResult.IsSucceeded)
            {
                return new Response<object>(
                    validationResult.Data,
                    validationResult.IsSucceeded,
                    message: validationResult.Message
                );
            }

            var detailsTable = new DataTable();
            detailsTable.Columns.Add("AccessoryInventoryDetailId", typeof(int));
            detailsTable.Columns.Add("AssetInventoryId", typeof(int));

            foreach (var detail in requestDto.AccessoryMappings)
            {
                detailsTable.Rows.Add(detail.AccessoryId, detail.AssetInventoryId);
            }

            int status = 0; string message = string.Empty; Guid requestId = Guid.Empty;  // Variable to capture RequestId
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@TTAccessoryMappings", detailsTable.AsTableValuedParameter("TTAccessoryMappings"));
            queryParameters.Add("@TargetUserId", requestDto.UserId);
            queryParameters.Add("@AssignedDate", requestDto.AssignedDate);
            queryParameters.Add("@Remarks", requestDto.Remarks);
            queryParameters.Add("@CreatedBy", requestDto.CreatedBy);
            queryParameters.Add("@RequestId", dbType: DbType.Guid, direction: ParameterDirection.Output);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(sql: "SP_UserAccessoryAllocation", param: queryParameters, commandType: CommandType.StoredProcedure);
                status = queryParameters.Get<int>("Status");
                message = queryParameters.Get<string>("Message");
                requestDto.RequestId = queryParameters.Get<Guid>("@RequestId");

            }
            return new Response<object>(requestDto, status == 1, message: message);
        }

        public async Task<Response<AccessoryAllocationDetailsDto>> GetAllocationDetailsAsync(Guid requestId)
        {
            var response = new AccessoryAllocationDetailsDto();
            string message = string.Empty;

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@RequestId", requestId);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            using var multi = await connection.QueryMultipleAsync(
                sql: "SP_GetAccessoryAllocationDetails",
                param: queryParameters,
                commandType: CommandType.StoredProcedure
            );

            response.Accessories = (await multi.ReadAsync<AccessoryDetailDto>()).AsList();
            response.UserInfo = await multi.ReadFirstOrDefaultAsync<UserAllocationInfoDto>();
            response.CreatedBy = await multi.ReadFirstOrDefaultAsync<AcknowledgedByUser>();

            response.UserInfo.RequestId = requestId;
            bool isSuccessful = response.Accessories != null && response.Accessories.Count > 0;
            message = isSuccessful ? "Accessory allocation details retrieved successfully." : "No data found.";

            return new Response<AccessoryAllocationDetailsDto>(response, isSuccessful, message);
        }

        private async Task<Response<List<AccessoryReplacementCycleDto>>> CheckAccessoryReplacementCycleAsync(AccessoryAllocationRequestDto requestDto)
        {
            var csvAccessoryInventoryDetailIds = requestDto.AccessoryMappings.Select(x => x.AccessoryId).ToList();
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@CSVAccessoryInventoryDetailIds", string.Join(",", csvAccessoryInventoryDetailIds));
            queryParameters.Add("@TargetUserId", requestDto.UserId);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            List<AccessoryReplacementCycleDto> pendingItems;

            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();

                var result = await connection.QueryAsync<AccessoryReplacementCycleDto>(
                    sql: "SP_ValidateAccessoryReplacementCycle",
                    param: queryParameters,
                    commandType: CommandType.StoredProcedure);

                pendingItems = [.. result];
            }

            var status = queryParameters.Get<int>("@Status");
            var message = queryParameters.Get<string>("@Message");
            return new Response<List<AccessoryReplacementCycleDto>>(pendingItems, status == 1, message: message);
        }

        public async Task<Response<AssetAcknowledgeDetailsResponse>> GetAssetAcknowledgeDetails(int userAssetTransactionId, string serialNumber)
        {
            var response = new AssetAcknowledgeDetailsResponse();
            string message = string.Empty;

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserAssetTransactionId", userAssetTransactionId);
            queryParameters.Add("@SerialNumber", serialNumber);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            using var multi = await connection.QueryMultipleAsync(
                sql: "SP_GetAssetAcknowledgeDetails",
                param: queryParameters,
                commandType: CommandType.StoredProcedure
            );

            // Map results
            response.CurrentAsset = await multi.ReadFirstOrDefaultAsync<ViewAssetInventoryDto>();
            response.PreviousAsset = await multi.ReadFirstOrDefaultAsync<ViewAssetInventoryDto>();
            response.Transaction = await multi.ReadFirstOrDefaultAsync<AssetAcknowledgementTransactionDto>();
            response.AssetAcknowledgement = await multi.ReadFirstOrDefaultAsync<AssetAcknowledgementDto>();
            try
            {
                response.SoftwareInventories = (await multi.ReadAsync<SoftwareInventoryDto>()).AsList();

                response.UserAccessoryTransaction = (await multi.ReadAsync<UserAccessoryTransactionViewDto>()).AsList();

            }
            catch (Exception ex)
            {

                throw;
            }

            response.CreatedBy = await multi.ReadFirstOrDefaultAsync<AcknowledgedByUser>();
            bool isSuccessful = response.CurrentAsset != null;
            message = isSuccessful ? "Asset acknowledge details retrieved successfully." : "No data found.";

            return new Response<AssetAcknowledgeDetailsResponse>(response, isSuccessful, message);
        }

        public async Task<Response<List<AssetInventoryViewDto>>> GetUserAssetsEligibleForReturnAsync(int userId)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserId", userId);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            var results = await connection.QueryAsync<AssetInventoryViewDto>(
                "SP_GetUserAssetEligibleForReturn",
                queryParameters,
                commandType: CommandType.StoredProcedure
            );

            var accessoryList = results.AsList(); // More efficient than ToList()

            return new Response<List<AssetInventoryViewDto>>(
                accessoryList,
                accessoryList.Count > 0, // More explicit than Any()
                "Data fetched successfully"
            );
        }

        public async Task<Response<List<AssetInventoryViewDto>>> GetUserAssetsEligibleForLicenseAsync(int userId)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserId", userId);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            var results = await connection.QueryAsync<AssetInventoryViewDto>(
                "SP_GetUserAssetEligibleForLicense",
                queryParameters,
                commandType: CommandType.StoredProcedure
            );

            var accessoryList = results.AsList(); // More efficient than ToList()

            return new Response<List<AssetInventoryViewDto>>(
                accessoryList,
                accessoryList.Count > 0, // More explicit than Any()
                "Data fetched successfully"
            );
        }

        public async Task<Response<List<DatacardViewDto>>> GetUserDatacardEligibleForReturnAsync(int userId)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserId", userId);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            var results = await connection.QueryAsync<DatacardViewDto>(
                "SP_GetUserDatacardEligibleForReturn",
                queryParameters,
                commandType: CommandType.StoredProcedure
            );

            var accessoryList = results.AsList(); // More efficient than ToList()

            return new Response<List<DatacardViewDto>>(
                accessoryList,
                accessoryList.Count > 0, // More explicit than Any()
                "Data fetched successfully"
            );
        }

        public async Task<Response<List<SoftwareInventoryDto>>> GetUserSoftwareEligibleForReturnAsync(int userId)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserId", userId);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            var results = await connection.QueryAsync<SoftwareInventoryDto>(
                "SP_GetUserSoftwareEligibleForReturn",
                queryParameters,
                commandType: CommandType.StoredProcedure
            );

            var accessoryList = results.AsList(); // More efficient than ToList()

            return new Response<List<SoftwareInventoryDto>>(
                accessoryList,
                accessoryList.Count > 0, // More explicit than Any()
                "Data fetched successfully"
            );
        }

        public async Task<Response<List<LicenceInventoryDto>>> GetUserSoftwareAllocateAsync(int userId)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserId", userId);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            var results = await connection.QueryAsync<LicenceInventoryDto>(
                "SP_GetUserSoftwareAllocatedForLicense",
                queryParameters,
                commandType: CommandType.StoredProcedure
            );

            var accessoryList = results.AsList(); // More efficient than ToList()

            return new Response<List<LicenceInventoryDto>>(
                accessoryList,
                accessoryList.Count > 0, // More explicit than Any()
                "Data fetched successfully"
            );
        }

        public async Task<Response<List<AccessoryInventoryDetailViewEligibleForReturnDto>>> GetUserAccessoriesEligibleForReturnAsync(int userId)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserId", userId);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            var results = await connection.QueryAsync<AccessoryInventoryDetailViewEligibleForReturnDto>(
                "SP_GetUserAccessoriesEligibleForReturn",
                queryParameters,
                commandType: CommandType.StoredProcedure
            );

            var accessoryList = results.AsList(); // More efficient than ToList()

            return new Response<List<AccessoryInventoryDetailViewEligibleForReturnDto>>(
                accessoryList,
                accessoryList.Count > 0, // More explicit than Any()
                "Data fetched successfully"
            );
        }

        public async Task<Response<ReturnRequestDto>> ReturnUserItemsAsync(ReturnRequestDto requestDto)
        {

            var detailsTable = new DataTable();
            detailsTable.Columns.Add("Type", typeof(int));
            detailsTable.Columns.Add("TransactionId", typeof(int));
            detailsTable.Columns.Add("Id", typeof(int));
            detailsTable.Columns.Add("StockCategoryId", typeof(int));
            detailsTable.Columns.Add("ConditionId", typeof(int));
            detailsTable.Columns.Add("Remarks", typeof(string));
            detailsTable.Columns.Add("ReturnedDate", typeof(DateTime));
            detailsTable.Columns.Add("AssetStatusId", typeof(int));


            foreach (var detail in requestDto.ReturnedItems)
            {
                detailsTable.Rows.Add(detail.Type, detail.TransactionId, detail.Id, detail.StockCategoryId, detail.ConditionId, detail.Remarks, detail.ReturnedOn, detail.AssetStatusId);
            }
            int status = 0; string message = string.Empty;
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserId", requestDto.UserId);
            queryParameters.Add("@ReturnItems", detailsTable.AsTableValuedParameter("TTUserMultipleReturnItems"));
            queryParameters.Add("@CreatedBy", requestDto.CreatedBy);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(sql: "SP_ReturnAssignedUserItems", param: queryParameters, commandType: CommandType.StoredProcedure);
                status = queryParameters.Get<int>("Status");
                message = queryParameters.Get<string>("Message");
            }
            return new Response<ReturnRequestDto>(requestDto, status == 1, message: message);
        }

        public async Task<Response<TransferAssetAccessoryDto>> AssetAccessoryTransferAsync(TransferAssetAccessoryDto requestDto)
        {
            var detailsTable = new DataTable();
            detailsTable.Columns.Add("TransactionId", typeof(int));
            detailsTable.Columns.Add("Type", typeof(string));
            foreach (var detail in requestDto.SelectedAssetAccessories)
            {
                detailsTable.Rows.Add(detail.TransactionId, detail.Type);
            }
            // Add datacards, map DataTranId to TransactionId
            if (requestDto.selectedDatacard != null)
            {
                foreach (var datacard in requestDto.selectedDatacard)
                {
                    detailsTable.Rows.Add(datacard.DataTranId, datacard.Type);
                }
            }

            var softwareTable = new DataTable();
            softwareTable.Columns.Add("SoftwareTransId", typeof(int));
            softwareTable.Columns.Add("TransactionId", typeof(int));   // nullable -> use DBNull.Value when null
            softwareTable.Columns.Add("Type", typeof(string));
            if (requestDto.selectedSoftware != null)
            {
                foreach (var s in requestDto.selectedSoftware)
                {
                    softwareTable.Rows.Add(
                        s.SoftwareTransId,
                        s.TransactionId.HasValue ? s.TransactionId.Value : (object)DBNull.Value,
                        s.Type
                    );
                }
            }


            int status = 0; string message = string.Empty;
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@FromUserId", requestDto.FromUserId);
            queryParameters.Add("@ToUserId", requestDto.ToUserId);
            queryParameters.Add("@TransferDate", requestDto.TransferDate);
            queryParameters.Add("@TransferRemark", requestDto.TransferRemark);
            queryParameters.Add("@TVPTransferItems", detailsTable.AsTableValuedParameter("TTTransferItems"));
            queryParameters.Add("@TVPTransferSoftware", softwareTable.AsTableValuedParameter("TTTransferSoftware"));
            queryParameters.Add("@CreatedBy", requestDto.CreatedBy);


            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(sql: "SP_TransferItems", param: queryParameters, commandType: CommandType.StoredProcedure);

                status = queryParameters.Get<int>("Status");
                message = queryParameters.Get<string>("Message");

            }

            return new Response<TransferAssetAccessoryDto>(requestDto, status == 1, message: message);
        }

        private Task<Response<TransferAssetAccessoryDto>> AssetTransferAsync(TransferAssetAccessoryDto requestDto)
        {
            throw new NotImplementedException();
        }

        private Task<Response<TransferAssetAccessoryDto>> AccessoryTransferAsync(TransferAssetAccessoryDto requestDto)
        {
            throw new NotImplementedException();
        }

        public async Task<Response<List<UserAssetTransactionDto>>> GetHistoryAssetTransactionAsync(int inventoryId)
        {

            var query = _context.V_UserAssetTransactions
                .AsNoTracking()
                .Where(t => t.AssetInventoryId == inventoryId);
            var dto = await query
                .OrderByDescending(t => t.Id)
                .Select(t => new UserAssetTransactionDto
                {
                    Id = t.Id,
                    AssetInventoryId = t.AssetInventoryId,
                    TransactionTypeId = t.TransactionTypeId,
                    TransactionType = t.TransactionType,
                    StatusId = t.StatusId,
                    TransferredToUserId = t.TransferredToUserId,
                    UserId = t.UserId,
                    UserName = t.UserName,
                    TransactionTimestamp = t.TransactionTimestamp,
                    ReturnConditionId = t.ReturnConditionId,
                    ReturnCondition = t.ReturnCondition
                })
                .ToListAsync();
            var success = dto != null;
            var message = success ? "Asset history fetched." : "No history found.";
            return new Response<List<UserAssetTransactionDto>>(dto, success, message);
        }

        public async Task<Response<DatacardAllocationRequestDto>> UserDatacardAllocationAsync(DatacardAllocationRequestDto requestDto)
        {
            int status = 0; string message = string.Empty;
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@DataCardId", requestDto.DatacardId);
            queryParameters.Add("@TargetUserId", requestDto.UserId);
            queryParameters.Add("@AssignedDate", requestDto.AssignedDate);
            //queryParameters.Add("@@Account", requestDto.Account);
            queryParameters.Add("@Remarks", requestDto.Remarks);
            //queryParameters.Add("@HasAcknowledgement", requestDto.HasAcknowledgement);            
            queryParameters.Add("@CreatedBy", requestDto.CreatedBy);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(sql: "SP_UserDatacardAllocation", param: queryParameters, commandType: CommandType.StoredProcedure);
                status = queryParameters.Get<int>("Status");
                message = queryParameters.Get<string>("Message");
            }
            return new Response<DatacardAllocationRequestDto>(requestDto, status == 1, message: message);
        }

        public async Task<Response<PoAcknowledgeDetailResponse>> GetPoAcknowledgeDetails(string purchaseOrderNumber)
        {
            var response = new PoAcknowledgeDetailResponse();
            string message = string.Empty;

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@purchaseOrderNumber", purchaseOrderNumber);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            using var multi = await connection.QueryMultipleAsync(
                sql: "SP_GetPoAcknowledgeDetails",
                param: queryParameters,
                commandType: CommandType.StoredProcedure
            );

            var firstResult = await multi.ReadFirstOrDefaultAsync<dynamic>();

            if (firstResult != null)
            {
                response.purchaseheader = new PurchaseOrderHeaders
                {
                    Id = firstResult.Id,
                    PurchaseOrderDate = firstResult.PurchaseOrderDate,
                    VendorId = firstResult.VendorId,
                    ShippingAddress = firstResult.ShippingAddress,
                    PurchaseOrderNumber = firstResult.PurchaseOrderNumber,
                    Reference0 = firstResult.Reference0,
                    Reference1 = firstResult.Reference1,
                    Remark = firstResult.Remark,
                    OrderType = firstResult.OrderType,
                    OASCode = firstResult.OASCode,
                    DepartmentId = firstResult.DepartmentId,
                    BillingAddress = firstResult.BillingAddress,
                    CKeditorContent = firstResult.CkeditorContent,
                    OrderPurchaseCode = firstResult.OrderPurchaseCode,
                    IsActive = firstResult.IsActive,
                    DisplayOrder = firstResult.DisplayOrder,
                    CreatedBy = firstResult.CreatedBy,
                    CreatedDate = firstResult.CreatedDate,
                    UpdatedBy = firstResult.UpdatedBy,
                    UpdatedDate = firstResult.UpdatedDate,
                    IsDeleted = firstResult.IsDeleted,
                    DeletedBy = firstResult.DeletedBy,
                    DeletedDate = firstResult.DeletedDate,
                    IsHeader = firstResult.IsHeader,
                    IsFooter = firstResult.IsFooter
                };

                response.VendorName = firstResult.VendorName;
                response.VendorAddress = firstResult.VendorAddress;
                response.VendorEmail = firstResult.VendorEmail;
                response.VendorPerson = firstResult.VendorPerson;
                response.VendorNumber = firstResult.VendorNumber;
            }

            // ⬇️ These two are now multiple rows
            response.scopeofwork = (await multi.ReadAsync<PurchaseOrderScopeOfWork>()).ToList();
            response.termAndConditions = (await multi.ReadAsync<PurchaseOrderTermAndConditions>()).ToList();

            bool isSuccessful = response.purchaseheader != null;
            message = isSuccessful ? "Po acknowledge details retrieved successfully." : "No data found.";

            return new Response<PoAcknowledgeDetailResponse>(response, isSuccessful, message);
        }


        public async Task<PagedList<UserAccessoryTransactionViewDto>> RetrievePaginatedAccessoryTransactionsAsync(AccessoryTransactionParams param)
        {
            // Ensure valid pagination parameters
            param.PageIndex = Math.Max(param.PageIndex, 1);
            param.PageSize = Math.Max(param.PageSize, 10);

            // Build filtered query
            var query = BuildFilteredAccessoryTransactionQuery(param);

            // Apply sorting
            query = ApplySorting(query, param.Sort);

            // Debug SQL (optional)
            Console.WriteLine(query.ToQueryString());

            // Get total count
            var totalCount = await query.CountAsync();

            // Map to DTO
            var projectedQuery = _mapper.ProjectTo<UserAccessoryTransactionViewDto>(query);

            // Return paginated result
            return await PagedList<UserAccessoryTransactionViewDto>.CreateAsync(
                projectedQuery,
                param.PageIndex,
                param.PageSize
            );
        }
        private IQueryable<UserAccessoryTransactionView> BuildFilteredAccessoryTransactionQuery(AccessoryTransactionParams param)
        {
            var query = _context.V_UserAccessoryTransactions
                .AsNoTracking()
                .Where(x => !x.IsDeleted);

            if (!string.IsNullOrWhiteSpace(param.AccessoryName))
                query = query.Where(x => x.AccessoryName.Contains(param.AccessoryName));

            if (!string.IsNullOrWhiteSpace(param.BrandName))
                query = query.Where(x => x.BrandName.Contains(param.BrandName));

            if (!string.IsNullOrWhiteSpace(param.SerialNumber))
                query = query.Where(x => x.SerialNumber.Contains(param.SerialNumber));

            if (!string.IsNullOrWhiteSpace(param.AssetName))
                query = query.Where(x => x.AssetName.Contains(param.AssetName));

            if (!string.IsNullOrWhiteSpace(param.AssetSerialNumber))
                query = query.Where(x => x.AssetSerialNumber.Contains(param.AssetSerialNumber));

            if (!string.IsNullOrWhiteSpace(param.FullName))
                query = query.Where(x => x.FullName.Contains(param.FullName));

            if (!string.IsNullOrWhiteSpace(param.WorkdayId))
                query = query.Where(x => x.WorkdayId.Contains(param.WorkdayId));

            if (!string.IsNullOrWhiteSpace(param.EmployeeCode))
                query = query.Where(x => x.EmployeeCode.Contains(param.EmployeeCode));

            if (!string.IsNullOrWhiteSpace(param.TransactionType))
                query = query.Where(x => x.TransactionType.Contains(param.TransactionType));

            if (!string.IsNullOrWhiteSpace(param.OfficialEmail))
                query = query.Where(x => x.OfficialEmail.Contains(param.OfficialEmail));

            if (!string.IsNullOrWhiteSpace(param.PersonalPhoneNumber))
                query = query.Where(x => x.PersonalPhoneNumber.Contains(param.PersonalPhoneNumber));

            if (!string.IsNullOrWhiteSpace(param.DepartmentName))
                query = query.Where(x => x.DepartmentName.Contains(param.DepartmentName));

            if (!string.IsNullOrWhiteSpace(param.BranchName))
                query = query.Where(x => x.BranchName.Contains(param.BranchName));

            if (!string.IsNullOrWhiteSpace(param.LocationName))
                query = query.Where(x => x.LocationName.Contains(param.LocationName));

            if (!string.IsNullOrWhiteSpace(param.Remarks))
                query = query.Where(x => x.Remarks.Contains(param.Remarks));

            if (!string.IsNullOrWhiteSpace(param.TransferRemark))
                query = query.Where(x => x.TransferRemark.Contains(param.TransferRemark));

            if (param.IsActive.HasValue)
                query = query.Where(x => x.IsActive == param.IsActive.Value);

            //if (param.TransactionDate.HasValue)
                //query = query.Where(x => x.TransactionTimestamp.Date == param.TransactionDate.Value.Date);

            //if (param.CreatedDate.HasValue)
                //query = query.Where(x => x.CreatedDate.Date == param.CreatedDate.Value.Date);

            if (param.FromDate.HasValue)
                query = query.Where(x => x.TransactionTimestamp.Date >= param.FromDate.Value.Date);

            if (param.ToDate.HasValue)
                query = query.Where(x => x.TransactionTimestamp.Date <= param.ToDate.Value.Date);

            return query;

        }
        private static IQueryable<UserAccessoryTransactionView> ApplySorting(IQueryable<UserAccessoryTransactionView> query, string sort)
        {
            if (string.IsNullOrWhiteSpace(sort))
                return query.OrderByDescending(x => x.Id);

            bool isDescending = sort.EndsWith(" desc", StringComparison.OrdinalIgnoreCase);
            string column = sort.Split(' ')[0];

            var property = typeof(UserAccessoryTransactionView)
                .GetProperty(column, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

            if (property == null)
                return query.OrderByDescending(x => x.Id);

            return isDescending
                ? query.OrderByDescending(x => EF.Property<object>(x, property.Name))
                : query.OrderBy(x => EF.Property<object>(x, property.Name));
        }


        public async Task<byte[]> ExportAccessoryTransactionsExcelAsync(AccessoryTransactionParams param)
        {
            var query = BuildFilteredAccessoryTransactionQuery(param);

            if (param.FromDate.HasValue)
                query = query.Where(x => x.CreatedDate.Date >= param.FromDate.Value.Date);

            if (param.ToDate.HasValue)
                query = query.Where(x => x.CreatedDate.Date <= param.ToDate.Value.Date);

            query = ApplySorting(query, param.Sort);

            // Get entity data
            var entities = await query.ToListAsync();

            // Map to DTO
            var data = _mapper.Map<List<UserAccessoryTransactionViewDto>>(entities);

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Accessory Transactions");

            // ======================================================
            // SINGLE SOURCE OF TRUTH (COLUMNS)
            // ======================================================

            var columns = new (string Header, Func<UserAccessoryTransactionViewDto, object> Value)[]
            {
                ("Accessory Name", x => x.AccessoryName),
                ("Brand Name", x => x.BrandName),
                ("Serial Number", x => x.SerialNumber),
                ("Quantity", x => x.Quantity),
                ("Allocated Date", x => x.TransactionTimestamp.Value.ToString("dd-MM-yyyy") ?? "N/A"),
                ("Transaction Type", x => x.TransactionType),
                ("Remarks", x => x.Remarks),
                ("Employee Name", x => x.FullName),
                ("Workday ID", x => x.WorkdayId),
                ("Employee Code", x => x.EmployeeCode),
                ("Official Email", x => x.OfficialEmail),
                ("Contact Number", x => x.PersonalPhoneNumber),
                ("Department", x => x.DepartmentName),
                ("Branch", x => x.BranchName),
                ("Location", x => x.LocationName),
                ("Created Date", x => x.CreatedDate.ToString("dd-MM-yyyy") ?? "N/A")
            };

            // ======================================================
            // WRITE HEADERS
            // ======================================================

            for (int col = 0; col < columns.Length; col++)
            {
                var cell = worksheet.Cells[1, col + 1];

                cell.Value = columns[col].Header;

                cell.Style.Font.Bold = true;
                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Gray);
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            }

            // ======================================================
            // WRITE DATA
            // ======================================================

            int row = 2;

            foreach (var item in data)
            {
                for (int col = 0; col < columns.Length; col++)
                {
                    worksheet.Cells[row, col + 1].Value =
                        columns[col].Value(item);
                }

                row++;
            }

            // ======================================================
            // FREEZE HEADER
            // ======================================================

            worksheet.View.FreezePanes(2, 1);

            // ======================================================
            // AUTO FIT
            // ======================================================

            if (worksheet.Dimension != null)
            {
                worksheet.Cells[worksheet.Dimension.Address]
                         .AutoFitColumns();
            }

            // ======================================================
            // ADD TABLE
            // ======================================================

            string lastColumn =
                ExcelCellAddress.GetColumnLetter(columns.Length);

            string tableRange =
                $"A1:{lastColumn}{data.Count + 1}";

            var table = worksheet.Tables.Add(
                worksheet.Cells[tableRange],
                "AccessoryTransactionsTable");

            table.TableStyle =
               OfficeOpenXml.Table.TableStyles.Light8;

            table.ShowFilter = true;

            return package.GetAsByteArray();
        }

    }
}
