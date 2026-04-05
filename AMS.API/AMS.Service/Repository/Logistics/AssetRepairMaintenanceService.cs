using AMS.Model.Dto;
using AMS.Model.Dto.Logistics.RepairMaintenance;
using AMS.Model.Response;
using AMS.Service.IRepository.Logistics;
using AMS.Service.Notifications.Logistics;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Data;

namespace AMS.Service.Repository.Logistics
{
    public class AssetRepairMaintenanceService(IConfiguration config, IdentityContextDto identityContext, RepairMaintenanceEmailNotifier emailNotifier) : IAssetRepairMaintenanceService
    {
        private readonly IConfiguration _config = config;
        private readonly IdentityContextDto _identityContext = identityContext;
        private readonly RepairMaintenanceEmailNotifier _emailNotifier = emailNotifier;

        #region Private Method
        private async Task<List<ViewAssetRepairMaintenanceItemDto>> FetchFilteredRepairMaintenanceItemsAsync(AssetRepairMaintenanceRequestFilterDto filter)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@FromDate", filter.FromDate);
            queryParameters.Add("@ToDate", filter.ToDate);
            queryParameters.Add("@Status", filter.Status);
            queryParameters.Add("@SearchTxt", filter.SearchTxt);
            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();
            var result = await connection.QueryAsync<ViewAssetRepairMaintenanceItemDto>(
                "SP_RepairMaintenanceItemGetFilteredList",
                queryParameters,
                commandType: CommandType.StoredProcedure
            );
            return [.. result];
        }

        #endregion

        #region Public Method
        public async Task<Response<List<RepairMaintenanceExestingResultDto>>> SubmitRepairRequestsAsync(List<RepairMaintenanceRequestDto> requests)
        {
            var detailsTable = new DataTable();
            detailsTable.Columns.Add("Id", typeof(int));
            detailsTable.Columns.Add("AssetInventoryId", typeof(int));
            detailsTable.Columns.Add("ProblemId", typeof(int));
            detailsTable.Columns.Add("RepairCost", typeof(decimal));
            detailsTable.Columns.Add("Remarks", typeof(string));

            foreach (var detail in requests)
            {
                detailsTable.Rows.Add(detail.Id, detail.AssetInventoryId, detail.ProblemId, detail.RepairCost, detail.Remarks);
            }
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@CreatedBy", _identityContext.UserId);
            queryParameters.Add("@TTAssetRepairMaintenanceItem", detailsTable.AsTableValuedParameter("TTAssetRepairMaintenanceItem"));
            queryParameters.Add("@RequestNumber", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);

            var result = await connection.QueryAsync<RepairMaintenanceExestingResultDto>(

                   "SP_ManageRepairMaintenanceRequest",
                   queryParameters,
                   commandType: CommandType.StoredProcedure
                   ).ConfigureAwait(false);

            var duplicateSerialNo = result.ToList();
            int status = queryParameters.Get<int>("@Status");
            string requestNumber = queryParameters.Get<string>("@RequestNumber");
            string message = queryParameters.Get<string>("@Message");
            if (status == 1)
            {
                await _emailNotifier.NotifyRepairMaintenanceRequestNotificationAsync(requestNumber);
            }
            return new Response<List<RepairMaintenanceExestingResultDto>>(duplicateSerialNo, status == 1, message: message);
        }

        public async Task<Response<List<ViewRepairMaintenanceRequestDto>>> GetRepairMaintenanceRequestsAsync(AssetRepairMaintenanceRequestFilterDto filter)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@FromDate", filter.FromDate);
            queryParameters.Add("@ToDate", filter.ToDate);
            queryParameters.Add("@SearchTxt", filter.SearchTxt);

            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            var result = await connection.QueryAsync<ViewRepairMaintenanceRequestDto>(
                "SP_GetAssetRepairMaintenanceRequest",
                queryParameters,
                commandType: CommandType.StoredProcedure
            );

            return new Response<List<ViewRepairMaintenanceRequestDto>>([.. result], result.Any(), result.Any() ? "Data fetched successfully." : "No records found.");

        }

        public async Task<Response<List<ViewAssetRepairMaintenanceItemDto>>> GetFilteredRepairMaintenanceItemsAsync(AssetRepairMaintenanceRequestFilterDto filter)
        {
            var result = await FetchFilteredRepairMaintenanceItemsAsync(filter);
            return new Response<List<ViewAssetRepairMaintenanceItemDto>>([.. result], result.Any(), result.Any() ? "Data fetched successfully." : "No records found.");
        }

        public async Task<Response<RepairMaintenanceDto>> GetRepaireRequestByRequestNumberAsync(string requestNumber)
        {
            var repairMaintenance = new RepairMaintenanceDto();
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@RequestNumber", requestNumber);

            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            using var multi = await connection.QueryMultipleAsync(
                "SP_GetRepairMaintenanceByRequestNumber",
                queryParameters,
                commandType: CommandType.StoredProcedure
            );

            // 1st result: header
            repairMaintenance.RepairMaintenanceRequest =
                await multi.ReadFirstOrDefaultAsync<ViewRepairMaintenanceRequestDto>();

            // 2nd result: items
            repairMaintenance.RepairMaintenanceItems =
                (await multi.ReadAsync<ViewAssetRepairMaintenanceItemDto>()).ToList();

            // ab yahan success decide karna aapke logic pe depend karega
            bool success = repairMaintenance.RepairMaintenanceRequest != null;
            string message = success
                ? "Repair & Maintenance request fetched successfully."
                : "No Repair & Maintenance request found.";

            return new Response<RepairMaintenanceDto>(repairMaintenance, success, message);
        }

        public async Task<Response<List<ViewAssetRepairMaintenanceItemDto>>> GetItemsByRequestNumberAsync(string requestNumber)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@RequestNumber", requestNumber);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            var result = await connection.QueryAsync<ViewAssetRepairMaintenanceItemDto>(
                "SP_GetRepairMaintenanceItemsByRequestNumber",
                queryParameters,
                commandType: CommandType.StoredProcedure
            );
            int status = queryParameters.Get<int>("@Status");
            string message = queryParameters.Get<string>("@Message");
            return new Response<List<ViewAssetRepairMaintenanceItemDto>>([.. result], status == 1, message);

        }

        public async Task<Response<string>> UpdateRequestStatusAsync(UpdateRepairStatusDto request)
        {
            var queryParameters = new DynamicParameters();

            // SP parameters mapping
            queryParameters.Add("@AssetRepairMaintenanceItemId", request.AssetRepairMaintenanceItemId);
            queryParameters.Add("@RequestStatus", request.Status);
            queryParameters.Add("@RepairDate", request.RepairDate);
            queryParameters.Add("@RepairCost", request.RepairCost);
            queryParameters.Add("@Part", request.Part);
            queryParameters.Add("@Remarks", request.Remarks);
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);

            // OUTPUT parameters
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);

            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            // Call update SP
            await connection.ExecuteAsync(
                "SP_UpdateRequestStatus",
                queryParameters,
                commandType: CommandType.StoredProcedure
            );

            // Read outputs
            int status = queryParameters.Get<int>("@Status");
            string message = queryParameters.Get<string>("@Message");

            return new Response<string>(null, status == 1, message);
        }

        public async Task<Response<bool>> UpdateInspectionDateAsync(UpdateRepairStatusDto request)
        {
            var queryParameters = new DynamicParameters();

            // SP parameters mapping
            queryParameters.Add("@AssetRepairMaintenanceItemId", request.AssetRepairMaintenanceItemId);
            queryParameters.Add("@InspectionDate", request.InspectionDate);
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);

            // OUTPUT parameters
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);

            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            // Call update SP
            await connection.ExecuteAsync(
                "SP_UpdateInspectionDate",
                queryParameters,
                commandType: CommandType.StoredProcedure
            );

            // Read outputs
            int status = queryParameters.Get<int>("@Status");
            string message = queryParameters.Get<string>("@Message");

            return new Response<bool>(status == 1, status == 1, message);


        }

        public async Task<Response<bool>> UpdateNonRepairableAsync(UpdateRepairStatusDto request)
        {
            var queryParameters = new DynamicParameters();

            // SP parameters mapping
            queryParameters.Add("@AssetRepairMaintenanceItemId", request.AssetRepairMaintenanceItemId);
            queryParameters.Add("@IsNonRepairable", request.IsNonRepairable);
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);

            // OUTPUT parameters
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);

            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            // Call update SP
            await connection.ExecuteAsync(
                "SP_UpdateRepairable",
                queryParameters,
                commandType: CommandType.StoredProcedure
            );

            // Read outputs
            int status = queryParameters.Get<int>("@Status");
            string message = queryParameters.Get<string>("@Message");

            return new Response<bool>(status == 1, status == 1, message);

        }




        public async Task<byte[]> ExportRepairMaintenanceAsync(AssetRepairMaintenanceRequestFilterDto filter)
        {
            // 🔹 Fetch filtered data
            var result = await FetchFilteredRepairMaintenanceItemsAsync(filter);

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Asset Inventory");

            // 🔹 Define headers
            string[] headers = {
                "Request Number", "Request Date", "Requester Name", "Workday ID", "Warehouse Name",
                "Asset", "Acquisition Type", "Serial Number", "Branch", "Model",
                "Problem", "Status", "Inspection Date", "Is Non Repairable",
                "Repair Date", "Repair Cost (₹)", "Part", "Remarks"
            };

            // 🔹 Write headers with styling
            for (int i = 0; i < headers.Length; i++)
            {
                var cell = worksheet.Cells[1, i + 1];
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Gray);
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                cell.Style.Border.BorderAround(ExcelBorderStyle.Thin);
            }

            // 🔹 Write data rows
            int row = 2;
            foreach (var item in result)
            {
                worksheet.Cells[row, 1].Value = item.RequestNumber;
                worksheet.Cells[row, 2].Value = item.RequestDate; // ✅ DateTime
                worksheet.Cells[row, 3].Value = item.RequesterName;
                worksheet.Cells[row, 4].Value = item.RequesterWorkdayId;
                worksheet.Cells[row, 5].Value = item.WarehouseName;
                worksheet.Cells[row, 6].Value = item.Asset;
                worksheet.Cells[row, 7].Value = item.AcquisitionType;
                worksheet.Cells[row, 8].Value = item.SerialNumber;
                worksheet.Cells[row, 9].Value = item.Branch;
                worksheet.Cells[row, 10].Value = item.Model;
                worksheet.Cells[row, 11].Value = item.Problem;
                worksheet.Cells[row, 12].Value = item.Status;
                worksheet.Cells[row, 13].Value = item.InspectionDate; // ✅ DateTime
                worksheet.Cells[row, 14].Value = item.IsNonRepairable ? "Yes" : "No";
                worksheet.Cells[row, 15].Value = item.RepairDate; // ✅ DateTime
                worksheet.Cells[row, 16].Value = item.RepairCost;
                worksheet.Cells[row, 17].Value = item.Part;
                worksheet.Cells[row, 18].Value = item.Remarks;

                row++;
            }

            // 🔹 Format date columns
            if (result.Any())
            {
                int totalRows = result.Count + 1; // +1 for header row

                worksheet.Cells[$"B2:B{totalRows}"].Style.Numberformat.Format = "dd-MM-yyyy"; // Request Date
                worksheet.Cells[$"M2:M{totalRows}"].Style.Numberformat.Format = "dd-MM-yyyy"; // Inspection Date
                worksheet.Cells[$"O2:O{totalRows}"].Style.Numberformat.Format = "dd-MM-yyyy"; // Repair Date
            }

            // 🔹 Auto-fit all columns first
            if (worksheet.Dimension != null)
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // 🔹 Fix width for columns Q (Part) and R (Remarks)
            worksheet.Column(17).Width = 25; // Q → Part
            worksheet.Column(18).Width = 45; // R → Remarks
            worksheet.Column(17).Style.WrapText = true;
            worksheet.Column(18).Style.WrapText = true;
            // 🔹 Add Excel table for better UI
            string lastCol = ExcelCellAddress.GetColumnLetter(headers.Length);
            string tableRange = $"A1:{lastCol}{result.Count + 1}";
            var table = worksheet.Tables.Add(worksheet.Cells[tableRange], "AssetInventoryTable");
            table.TableStyle = OfficeOpenXml.Table.TableStyles.Light8;
            table.ShowFilter = true;

            return package.GetAsByteArray();
        }

    }
    #endregion
}
