using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.Request;
using AMS.Model.Dto.Request.Asset;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Entities.Views.Asset;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using AMS.Service.Helper.Excel;
using AMS.Service.Helper.Extension;
using AMS.Service.IRepository;
using AMS.Service.Utilities;
using AutoMapper;
using Dapper;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Data;
using System.Globalization;
using System.Linq.Expressions;

namespace AMS.Service.Repository
{
    public class AssetInventoryVerificationService(IConfiguration config, IdentityContextDto identityContext, IMapper mapper, ApplicationDbContext context,
        UtilityService utilityService, BulkInsertUtility _bulkInsertUtility) : IAssetInventoryVerificationService
    {


        private readonly IConfiguration _config = config;
        private readonly IMapper _mapper = mapper;
        private readonly ApplicationDbContext _context = context;
        private readonly IdentityContextDto _identityContext = identityContext;
        private readonly UtilityService _utilityService = utilityService;

        #region public methods
        public async Task<(PagedList<AssetInventoryApprovalDto> Data, string ReferenceNumber)> GetAssetInventoryApprovalRequestsAsync(AssetInventoryApprovalParams inventoryParams)
        {


            var userRoles = _utilityService.GetUserRoles(_identityContext.UserId);
            if (userRoles.Any(r => r.Name.ToLower() == "blm"))
            {
                return await GetBLMAssetInventoryApprovalRequestsAsync(inventoryParams);
            }
            else if (userRoles.Any(r => r.Name.ToLower() == "admin"))
            {
                return await GetLogisticsAdminAssetInventoryApprovalRequestsAsync(inventoryParams);
            }
            else
            {
                throw new UnauthorizedAccessException("Role not supported.");
            }

        }
        private async Task<(PagedList<AssetInventoryApprovalDto> Data, string ReferenceNumber)> GetBLMAssetInventoryApprovalRequestsAsync(AssetInventoryApprovalParams inventoryParams)
        {
            DateTime monthStartDate = DateTime.ParseExact(
                inventoryParams.YearMonth + "-01",
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture
            );

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@YearMonth", monthStartDate);
            queryParameters.Add("@UserId", _identityContext.UserId);
            queryParameters.Add("@Offset", inventoryParams.PageIndex);
            queryParameters.Add("@Limit", inventoryParams.PageSize);
            queryParameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
            queryParameters.Add("@ReferenceNumber", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);

            IEnumerable<AssetInventoryApprovalDto> result;

            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                result = await connection.QueryAsync<AssetInventoryApprovalDto>(
                    sql: "SP_GetBLMAssetInventoryApprovalRequests",
                    param: queryParameters,
                    commandType: CommandType.StoredProcedure);
            }

            var totalCount = queryParameters.Get<int>("@TotalCount");
            var referenceNumber = queryParameters.Get<string>("@ReferenceNumber");

            var resultList = result.ToList();
            var pagedList = await PagedList<AssetInventoryApprovalDto>.FromResultAsync(
                resultList, totalCount, inventoryParams.PageIndex, inventoryParams.PageSize);

            return (pagedList, referenceNumber);
        }
        private async Task<(PagedList<AssetInventoryApprovalDto> Data, string ReferenceNumber)> GetLogisticsAdminAssetInventoryApprovalRequestsAsync(AssetInventoryApprovalParams inventoryParams)
        {
            DateTime monthStartDate = DateTime.ParseExact(
                inventoryParams.YearMonth + "-01",
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture
            );

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@ReferenceNumber", inventoryParams.ReferenceNumber);
            queryParameters.Add("@Offset", inventoryParams.PageIndex);
            queryParameters.Add("@Limit", inventoryParams.PageSize);
            queryParameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
            IEnumerable<AssetInventoryApprovalDto> result;

            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                result = await connection.QueryAsync<AssetInventoryApprovalDto>(
                    sql: "SP_GetAssetInventoryApprovalAdmin",
                    param: queryParameters,
                    commandType: CommandType.StoredProcedure);
            }

            var totalCount = queryParameters.Get<int>("@TotalCount");

            var resultList = result.ToList();
            var pagedList = await PagedList<AssetInventoryApprovalDto>.FromResultAsync(
                resultList, totalCount, inventoryParams.PageIndex, inventoryParams.PageSize);

            return (pagedList, inventoryParams.ReferenceNumber);
        }
        #endregion

        #region
        public async Task<byte[]> ExportAssetInventoryApprovalRequestsAsync(AssetInventoryApprovalParams approvalParams)
        {
            var userRoles = _utilityService.GetUserRoles(_identityContext.UserId);

            if (userRoles.Any(r => r.Name.Equals("blm", StringComparison.OrdinalIgnoreCase)))
            {
                var approvalList = await GetApprovalsAsync(approvalParams);
                return await GenerateExcelAsync(approvalList);
            }
            else if (userRoles.Any(r => r.Name.Equals("admin", StringComparison.OrdinalIgnoreCase)))
            {
                var header = await _context.V_AssetInventoryVerificationSummary.Where(a => a.ReferenceNumber == approvalParams.ReferenceNumber).FirstOrDefaultAsync();
                approvalParams.YearMonth = header.YearMonth.ToString("yyyy-MM-dd");
                approvalParams.VerifiedByUserId = header.VerifiedByUserId;
                var approvalList = await GetApprovalsAsync(approvalParams);
                return await GenerateExcelAsync(approvalList);
            }
            else
            {
                throw new UnauthorizedAccessException("Role not supported.");
            }
        }
        private async Task<List<AssetInventoryApprovalDto>> GetApprovalsAsync(AssetInventoryApprovalParams approvalParams)
        {
            DateTime monthStartDate = DateTime.ParseExact(
                approvalParams.YearMonth + "-01",
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture
            );

            var dbParams = new DynamicParameters();
            dbParams.Add("@YearMonth", monthStartDate);
            dbParams.Add("@UserId", _identityContext.UserId);

            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            var approvals = await connection.QueryAsync<AssetInventoryApprovalDto>(
                sql: "SP_ExportAssetInventoryApprovalRequests",
                param: dbParams,
                commandType: CommandType.StoredProcedure
            );
            return approvals.ToList();
        }
        private async Task<byte[]> GenerateExcelAsync(List<AssetInventoryApprovalDto> approvalList)
        {
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("AssetInventory");

            string[] columnHeaders =
            [
                "ReferenceNumber","YearMonth","HeaderStatus","Ownership","AcquisitionType","Asset",
        "Brand","Model","SAPCode","SerialNumber","Branch","Location","Region",
        "Warehouse","Vendor","AssetCondition","Remarks"
            ];

            // ✅ Add headers
            for (int i = 0; i < columnHeaders.Length; i++)
            {
                var cell = worksheet.Cells[1, i + 1];
                cell.Value = columnHeaders[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 112, 192));
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            // ✅ Fill rows
            int currentRow = 2;
            foreach (var approval in approvalList)
            {
                int colIndex = 1;
                worksheet.Cells[currentRow, colIndex++].Value = approval.ReferenceNumber;
                worksheet.Cells[currentRow, colIndex++].Value = approval.YearMonth?.ToString("yyyy-MM") ?? string.Empty;
                worksheet.Cells[currentRow, colIndex++].Value = approval.HeaderStatus;
                worksheet.Cells[currentRow, colIndex++].Value = approval.OwnershipCode;
                worksheet.Cells[currentRow, colIndex++].Value = approval.AcquisitionType;
                worksheet.Cells[currentRow, colIndex++].Value = approval.Asset;
                worksheet.Cells[currentRow, colIndex++].Value = approval.Brand;
                worksheet.Cells[currentRow, colIndex++].Value = approval.Model;
                worksheet.Cells[currentRow, colIndex++].Value = approval.SAPCode;
                worksheet.Cells[currentRow, colIndex++].Value = approval.SerialNumber;
                worksheet.Cells[currentRow, colIndex++].Value = approval.Branch;
                worksheet.Cells[currentRow, colIndex++].Value = approval.Location;
                worksheet.Cells[currentRow, colIndex++].Value = approval.Region;
                worksheet.Cells[currentRow, colIndex++].Value = approval.Warehouse;
                worksheet.Cells[currentRow, colIndex++].Value = approval.Vendor;
                worksheet.Cells[currentRow, colIndex++].Value = approval.AssetCondition;
                worksheet.Cells[currentRow, colIndex++].Value = approval.Remarks;
                currentRow++;
            }

            if (worksheet.Dimension != null)
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            worksheet.Column(17).Width = 25;
            worksheet.Column(18).AutoFit();

            // ✅ Dropdown setup
            var listSheet = package.Workbook.Worksheets.FirstOrDefault(ws => ws.Name == "Lists")
                         ?? package.Workbook.Worksheets.Add("Lists");

            listSheet.Hidden = eWorkSheetHidden.VeryHidden;
            listSheet.Cells.Clear();

            const int dynamicRange = 2000;
            await ExcelWorksheetUtility.AddDropdownFromDb(
                _context.ConditionMasters.Where(c => !c.IsDeleted),
                c => c.Name.Trim(),
                listSheet,
                worksheet,
                "AssetCondition",
                $"P2:P{dynamicRange}",
                1
            );

            worksheet.Cells.Style.Locked = true;
            worksheet.Cells["P2:P2000"].Style.Locked = false;
            worksheet.Cells["Q2:Q2000"].Style.Locked = false;

            string lastColumn = worksheet.Cells[1, columnHeaders.Length].Address[..^1];
            string tableRange = $"A1:{lastColumn}{approvalList.Count + 1}";

            var table = worksheet.Tables.Add(worksheet.Cells[tableRange], "AssetInventoryTable");
            table.TableStyle = OfficeOpenXml.Table.TableStyles.Light8;
            table.ShowFilter = true;

            worksheet.Cells[1, 1, approvalList.Count + 1, columnHeaders.Length].AutoFilter = true;

            worksheet.Protection.AllowSelectLockedCells = true;
            worksheet.Protection.AllowSelectUnlockedCells = true;
            worksheet.Protection.AllowFormatColumns = true;
            worksheet.Protection.AllowAutoFilter = true;
            worksheet.Protection.IsProtected = true;

            return package.GetAsByteArray();
        }
        #endregion

        #region
        public async Task<Response<object>> UploadApprovalExcelAsync(Stream fileStream, string yearMonth)
        {
            if (fileStream == null || fileStream.Length == 0)
                return new Response<object>(null, false, "No file uploaded. Please select a valid Excel file.");

            var user = await _utilityService.GetUserByIdAsync(_identityContext.UserId.ToString()).ConfigureAwait(false);
            if (user == null)
                return new Response<object>(null, false, "Invalid user. Unable to process the request.");

            var assetData = ExcelHelper.ConvertExcelToDataTable(fileStream);
            if (assetData == null || assetData.Rows.Count == 0)
                return new Response<object>(null, false, "Uploaded file does not contain any valid records.");

            var requiredColumns = new Dictionary<string, Type>
            {
                { "YearMonth", typeof(string) },
                { "CreatedBy", typeof(int) },
                { "OrganizationId", typeof(int) },
                { "DepartmentId", typeof(int) }
            };
            _bulkInsertUtility.AddMissingColumns(assetData, requiredColumns);

            if (!int.TryParse(_identityContext.UserId.ToString(), out var createdBy)) createdBy = 0;


            DateTime monthStartDate = DateTime.ParseExact(yearMonth + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture);

            var parameters = new DynamicParameters();

            foreach (DataRow row in assetData.Rows)
            {
                row["YearMonth"] = monthStartDate;
                row["CreatedBy"] = createdBy;
                row["OrganizationId"] = user.OrganizationId;
                row["DepartmentId"] = user.DepartmentId;
            }

            ExcelHelper.NormalizeColumnNames(assetData);

            var (rowsInserted, requestId) = await _bulkInsertUtility
                .InsertBulkAssetInventoriesAsync(assetData, "AssetInventoryVerificationDetailsImports", batchSize: 10000)
                .ConfigureAwait(false);

            if (rowsInserted == 0)
                return new Response<object>(null, false, "Validation failed. No records could be staged for import.");
            else
                await ExecuteProcessUploadApprovalDataAsync(requestId, monthStartDate);
            return new Response<object>(
                new { RequestId = requestId },
                true,
                $"Validation successful. {rowsInserted} records are ready for import. Request ID: {requestId}."
            );
        }
        private async Task ExecuteProcessUploadApprovalDataAsync(Guid requestNumber, DateTime yearMonth)
        {
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                if (connection.State == ConnectionState.Closed)
                    await connection.OpenAsync();

                var parameters = new DynamicParameters();
                parameters.Add("@RequestNumber", requestNumber, DbType.Guid);
                parameters.Add("@YearMonth", yearMonth, DbType.Date);
                parameters.Add("@OrganizationId", _identityContext.OrganizationId, DbType.Int32);
                parameters.Add("@DepartmentId", _identityContext.DepartmentId, DbType.Int32);
                parameters.Add("@VerifiedByUserId", _identityContext.UserId, DbType.Int32);

                await connection.ExecuteAsync(
                    "SP_ProcessUploadApprovalData",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
        }
        #endregion

        public async Task<Response<string>> SubmitAssetInventoryApprovalAsync(string referenceNumber)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();
            var parameters = new DynamicParameters();
            parameters.Add("@ReferenceNumber", referenceNumber);
            parameters.Add("@UserId", _identityContext.UserId);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);
            parameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "SP_SubmitAssetInventoryApproval",
                parameters,
                commandType: CommandType.StoredProcedure
            );
            var message = parameters.Get<string>("@Message");
            var status = parameters.Get<int>("@Status");
            return new Response<string>(null, status == 1, message: message);
        }

        public async Task<Response<string>> SetAssetInventoryApprovalStatusAsync(AssetInventoryApprovalUpdateRequest updateRequest, CancellationToken cancellationToken = default)
        {
            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var parameters = new DynamicParameters();
            parameters.Add("@ReferenceNumber", updateRequest.ReferenceNumber);
            parameters.Add("@ApprovalStatus", updateRequest.ApprovalStatus);
            parameters.Add("@Remarks", updateRequest.Remarks ?? string.Empty); // null-safe
            parameters.Add("@ApproverId", _identityContext.UserId);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);
            parameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                sql: "SP_UpdateAssetInventoryApprovalStatus",
                param: parameters,
                commandType: CommandType.StoredProcedure,
                commandTimeout: 60 // avoid indefinite execution
            );

            var message = parameters.Get<string>("@Message");
            var status = parameters.Get<int>("@Status");
            return new Response<string>(null, status == 1, message: message);
        }

        public async Task<Response<string>> ProcessAssetInventoryApprovalAsync(ProcessAssetInventoryApprovalRequest request)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            var parameters = new DynamicParameters();
            parameters.Add("@HeaderId", request.HeaderId);
            parameters.Add("@ApproverId", _identityContext.UserId);
            parameters.Add("@Remarks", string.IsNullOrEmpty(request.Remarks) ? null : request.Remarks);
            parameters.Add("@ApprovalStatus", request.ApprovalStatus);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);
            parameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "SP_ProcessAssetInventoryApproval",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            var message = parameters.Get<string>("@Message");
            var status = parameters.Get<int>("@Status");

            return new Response<string>(null, status == 1, message: message);
        }

        public async Task<PagedList<AssetInventoryVerificationSummaryDto>> GetAssetInventoryVerificationSummaryAsync(AssetInventoryVerificationFilter inventoryParams)
        {
            var user = await _utilityService.GetUserByIdAsync(_identityContext.UserId.ToString());
            // Ensure valid pagination parameters
            inventoryParams.PageIndex = Math.Max(inventoryParams.PageIndex, 1);
            inventoryParams.PageSize = Math.Max(inventoryParams.PageSize, 10);

            int pageIndex = Math.Max(inventoryParams.PageIndex, 1);
            int pageSize = Math.Max(inventoryParams.PageSize, 10);

            //Construct the base query with filters applied
            var query = _context.V_AssetInventoryVerificationSummary
            .Where(r => !r.IsDeleted && r.Status != "DRAFT")
            .ApplyFilters(inventoryParams)
            .ApplySorting(inventoryParams.Sort);

            var sqlQuery = query.ToQueryString();

            Console.WriteLine(sqlQuery);

            // Fetch total count before pagination
            int totalCount = await query.CountAsync();

            // Execute query and map results
            var viewAssetInventories = _mapper.ProjectTo<AssetInventoryVerificationSummaryDto>(query);
            // Return paginated result
            return await PagedList<AssetInventoryVerificationSummaryDto>.CreateAsync(viewAssetInventories, inventoryParams.PageIndex, inventoryParams.PageSize);
        }




    }
}
