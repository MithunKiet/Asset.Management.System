using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.Logistics.RepairMaintenance;
using AMS.Model.Dto.Logistics.Transfer;
using AMS.Model.Response;
using AMS.Service.IRepository.Logistics;
using AMS.Service.Notifications.Logistics;
using Dapper;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace AMS.Service.Repository.Logistics
{
    public class AssetTransferService(IConfiguration config, IdentityContextDto identityContext, TransferEmailNotifier emailNotifier,
        ApplicationDbContext context) : IAssetTransferService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IConfiguration _config = config;
        private readonly IdentityContextDto _identityContext = identityContext;
        private readonly TransferEmailNotifier _emailNotifier = emailNotifier;

        #region Private Method
        private async Task<List<ViewTransferDetailsDto>> FetchFilteredTransferDetailsAsync(TransferDetailsRequestFilterDto filter)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@FromDate", filter.FromDate);
            queryParameters.Add("@ToDate", filter.ToDate);
            queryParameters.Add("@Status", filter.Status);
            queryParameters.Add("@SearchTxt", filter.SearchTxt);
            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();
            var result = await connection.QueryAsync<ViewTransferDetailsDto>(
                "SP_TransferDetailsFilteredList",
                queryParameters,
                commandType: CommandType.StoredProcedure
            );
            return [.. result];
        }

        private async Task<List<ViewTransferDetailsDto>> FetchtInTransitFilteredTransferDetailsAsync(TransferDetailsRequestFilterDto filter)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@ToWarehouseId", _identityContext.WarehouseId);
            queryParameters.Add("@FromDate", filter.FromDate);
            queryParameters.Add("@ToDate", filter.ToDate);
            queryParameters.Add("@Status", filter.Status);
            queryParameters.Add("@SearchTxt", filter.SearchTxt);
            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();
            var result = await connection.QueryAsync<ViewTransferDetailsDto>(
                "SP_GetInTransitTransferDetailsFilteredList",
                queryParameters,
                commandType: CommandType.StoredProcedure
            );
            return [.. result];
        }

        #endregion


        #region Public Method
        public async Task<Response<List<TransferExestingResultDto>>> ExecuteManageTransferRequestAsync(List<TransferRequestDto> requests)
        {
            var detailsTable = new DataTable();
            detailsTable.Columns.Add("Id", typeof(int));
            detailsTable.Columns.Add("AssetInventoryId", typeof(int));
            detailsTable.Columns.Add("ToWarehouseId", typeof(decimal));
            detailsTable.Columns.Add("Remarks", typeof(string));

            foreach (var detail in requests)
            {
                detailsTable.Rows.Add(detail.Id, detail.AssetInventoryId, detail.ToWarehouseId, detail.Remarks);
            }
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@CreatedBy", _identityContext.UserId);
            queryParameters.Add("@TTTransferDetails", detailsTable.AsTableValuedParameter("TTTransferDetails"));
            queryParameters.Add("@RequestNumber", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);

            var result = await connection.QueryAsync<TransferExestingResultDto>(
                   "SP_ManageTransferRequest",
                   queryParameters,
                   commandType: CommandType.StoredProcedure
                   ).ConfigureAwait(false);

            var duplicateSerialNo = result.ToList();
            int status = queryParameters.Get<int>("@Status");
            string requestNumber = queryParameters.Get<string>("@RequestNumber");
            string message = queryParameters.Get<string>("@Message");
            if (status == 1)
            {
                await _emailNotifier.SendTransferRequestNotificationAsync(requestNumber);
            }
            return new Response<List<TransferExestingResultDto>>(duplicateSerialNo, status == 1, message: message);
        }

        public async Task<Response<List<ViewTransferDetailsDto>>> GetFilteredTransferDetailsAsync(TransferDetailsRequestFilterDto filter)
        {
            var result = await FetchFilteredTransferDetailsAsync(filter);
            return new Response<List<ViewTransferDetailsDto>>([.. result], result.Any(), result.Any() ? "Data fetched successfully." : "No records found.");
        }
        public async Task<Response<List<ViewTransferDetailsDto>>> GetInTransitFilteredTransferDetailsAsync(TransferDetailsRequestFilterDto filter)
        {
            var result = await FetchtInTransitFilteredTransferDetailsAsync(filter);
            return new Response<List<ViewTransferDetailsDto>>([.. result], result.Any(), result.Any() ? "Data fetched successfully." : "No records found.");
        }


        public async Task<Response<string>> ApproveTransferDetailsAsync(List<int> ids)
        {
            if (ids == null || ids.Count == 0)
                return new Response<string>(null, false, "No transfer items selected.");

            var detailsTable = new DataTable();
            detailsTable.Columns.Add("Id", typeof(int));

            foreach (var id in ids)
                detailsTable.Rows.Add(id);

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@TransferDetailIds", detailsTable.AsTableValuedParameter("TTTransferDetailIds"));
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);

            var rowsAffected = await connection.ExecuteAsync(
                "SP_ApproveTransferDetails",
                queryParameters,
                commandType: CommandType.StoredProcedure
            ).ConfigureAwait(false);

            string message = queryParameters.Get<string>("@Message");
            int status = queryParameters.Get<int>("@Status");

            if (status == 1)
            {
                await _emailNotifier.NotifyAssetTransferAfterApprovedAsync(ids);
            }
            // ✅ Return final response
            return new Response<string>(
                data: null,
                succeeded: status == 1,
                message: message
            );
        }

        public async Task<Response<string>> RejectTransferDetailsAsync(List<int> ids)
        {
            if (ids == null || ids.Count == 0)
                return new Response<string>(null, false, "No transfer items selected.");

            var detailsTable = new DataTable();
            detailsTable.Columns.Add("Id", typeof(int));

            foreach (var id in ids)
                detailsTable.Rows.Add(id);

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@TransferDetailIds", detailsTable.AsTableValuedParameter("TTTransferDetailIds"));
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);

            var rowsAffected = await connection.ExecuteAsync(
                "SP_RejectTransferDetails",
                queryParameters,
                commandType: CommandType.StoredProcedure
            ).ConfigureAwait(false);

            string message = queryParameters.Get<string>("@Message");
            int status = queryParameters.Get<int>("@Status");

            if (status == 1)
            {
                await _emailNotifier.NotifyAssetTransferRejectedAsync(ids);
            }
            // ✅ Return final response
            return new Response<string>(
                data: null,
                succeeded: status == 1,
                message: message
            );
        }

        public async Task<Response<List<ViewTransferDetailsDto>>> GetApprovedTransferDetailsAsync(TransferDetailsRequestFilterDto filter)
        {
            var result = await FetchFilteredTransferDetailsAsync(filter);
            return new Response<List<ViewTransferDetailsDto>>([.. result], result.Any(), result.Any() ? "Data fetched successfully." : "No records found.");

        }

        public async Task<Response<string>> UploadTransferDocsAsync(IFormFile file, int transferDetailId, string rootPath, string baseUrl)
        {
            if (file == null || file.Length == 0)
                return new Response<string>(null, false, "Invalid file. Please upload a valid document.");

            var assetInventory = await _context.TransferDetails
                .FirstOrDefaultAsync(x => x.Id == transferDetailId);

            if (assetInventory == null)
                return new Response<string>(null, false, "Asset inventory not found.");

            if (!string.Equals(assetInventory.Status, "Approved", StringComparison.OrdinalIgnoreCase))
            {
                return new Response<string>(
                    null,
                    false,
                    $"Asset status is '{assetInventory.Status}'. Only Approved assets are allowed for this action."
                );
            }

            // Define directory structure
            string folderPath = Path.Combine(rootPath, "documents", "logistics/transfer", DateTime.Now.Year.ToString(), DateTime.Now.ToString("MMM"));
            Directory.CreateDirectory(folderPath);

            // Extract file extension safely
            string fileExtension = Path.GetExtension(file.FileName);
            if (string.IsNullOrEmpty(fileExtension))
                return new Response<string>(null, false, "Invalid file type. File must have an extension.");

            // Generate a unique file name
            string fileName = $"TransferAsset_{transferDetailId}_{DateTime.Now.Ticks}{fileExtension}";

            // Save the file
            string filePath = Path.Combine(folderPath, fileName);
            await using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // Construct file URL
            string fileUrl = $"{baseUrl}documents/logistics/transfer/{DateTime.Now.Year}/{DateTime.Now:MMM}/{fileName}";

            // Save changes
            assetInventory.DocumentName = fileName;
            assetInventory.DocumentPath = fileUrl;
            await _context.SaveChangesAsync();

            return new Response<string>(fileUrl, true, "File uploaded successfully.");

        }

        public async Task<Response<string>> UpdateDispatchDetailsAsync(UpdateDispatchDetailDto request)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@TransferDetailId", request.TransferDetailId);
            queryParameters.Add("@LRNumber", request.LRNumber);
            queryParameters.Add("@LRDate", request.LRDate);
            queryParameters.Add("@InvoiceOrChallanNo", request.InvoiceOrChallanNo);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);

            var rowsAffected = await connection.ExecuteAsync(
                "SP_UpdateDispatchDetails",
                queryParameters,
                commandType: CommandType.StoredProcedure
            ).ConfigureAwait(false);

            string message = queryParameters.Get<string>("@Message");
            int status = queryParameters.Get<int>("@Status");

            // ✅ Return final response
            return new Response<string>(
                data: null,
                succeeded: status == 1,
                message: message
            );
        }


        public async Task<Response<string>> UpdateDispatchDetailsAsync(List<UpdateDispatchDetailDto> request)
        {
            var dt = new DataTable();
            dt.Columns.Add("TransferDetailId", typeof(int));
            dt.Columns.Add("LRNumber", typeof(string));
            dt.Columns.Add("LRDate", typeof(DateTime));
            dt.Columns.Add("InvoiceOrChallanNo", typeof(string));

            // ✅ Fill TVP rows from request list
            foreach (var item in request)
            {
                dt.Rows.Add(
                   item.TransferDetailId,
                    (object)item.LRNumber?.Trim() ?? DBNull.Value,
                    item.LRDate,
                    (object)item.InvoiceOrChallanNo?.Trim() ?? DBNull.Value
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@LoggedUserId", _identityContext.UserId);
            parameters.Add("@TTDispatchDetails", dt.AsTableValuedParameter("TTDispatchDetails"));

            parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 512);
            parameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);

            await connection.ExecuteAsync(
                "SP_UpsertTransferDispatchDetails",
                parameters,
                commandType: CommandType.StoredProcedure
            ).ConfigureAwait(false);

            string message = parameters.Get<string>("@Message");
            int status = parameters.Get<int>("@Status");
            if (status == 1)
            {
                var ids = request.Select(a => a.TransferDetailId).ToList();
                await _emailNotifier.SendInTransitNotificationsAsync(ids);
            }
            return new Response<string>(
                data: null,
                succeeded: status == 1,
                message: message
            );
        }

        public async Task<byte[]> ExportTransferAssetDetailsAsync(TransferDetailsRequestFilterDto filter)
        {
            // 🔹 Fetch filtered data
            var result = await FetchFilteredTransferDetailsAsync(filter);

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Asset Inventory");

            // 🔹 Define headers
            string[] headers = [
                        "Request Number", "Request Date", "Requester Workday ID", "Requester Name",
                        "Asset", "Brand", "Model", "Admin Asset Code", "Department Asset Code", "Serial Number",
                        "From Warehouse Name", "From Warehouse Plant Code", "To Warehouse Name", "To Warehouse Plant Code",
                        "Approver Workday ID", "Approver Name", "Approval Date",
                        "LR Number", "LR Date", "Invoice / Challan No", "Document Path", "Document Name",
                        "Status", "Acceptance Date", "Remarks"
                    ];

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
                worksheet.Cells[row, 2].Value = item.RequestDate;
                worksheet.Cells[row, 3].Value = item.RequesterWorkdayId;
                worksheet.Cells[row, 4].Value = item.RequesterName;
                worksheet.Cells[row, 5].Value = item.Asset;
                worksheet.Cells[row, 6].Value = item.Brand;
                worksheet.Cells[row, 7].Value = item.Model;
                worksheet.Cells[row, 8].Value = item.AdminAssetCode;
                worksheet.Cells[row, 9].Value = item.DepartmentAssetCode;
                worksheet.Cells[row, 10].Value = item.SerialNumber;
                worksheet.Cells[row, 11].Value = item.FromWarehouseName;
                worksheet.Cells[row, 12].Value = item.FromWarehousePlantCode;
                worksheet.Cells[row, 13].Value = item.ToWarehouseName;
                worksheet.Cells[row, 14].Value = item.ToWarehousePlantCode;
                worksheet.Cells[row, 15].Value = item.ApproverWorkdayId;
                worksheet.Cells[row, 16].Value = item.ApproverName;
                worksheet.Cells[row, 17].Value = item.ApprovalDate;
                worksheet.Cells[row, 18].Value = item.LRNumber;
                worksheet.Cells[row, 19].Value = item.LRDate;
                worksheet.Cells[row, 20].Value = item.InvoiceOrChallanNo;
                worksheet.Cells[row, 21].Value = item.DocumentPath;
                worksheet.Cells[row, 22].Value = item.DocumentName;
                worksheet.Cells[row, 23].Value = item.Status;
                worksheet.Cells[row, 24].Value = item.AcceptanceDate;
                worksheet.Cells[row, 25].Value = item.Remarks;

                row++;
            }

            // 🔹 Format date columns
            if (result.Any())
            {
                int totalRows = result.Count + 1; // +1 for header row

                worksheet.Cells[$"B2:B{totalRows}"].Style.Numberformat.Format = "dd-MM-yyyy"; // Request Date
                worksheet.Cells[$"Q2:Q{totalRows}"].Style.Numberformat.Format = "dd-MM-yyyy"; // Inspection Date
                worksheet.Cells[$"S2:S{totalRows}"].Style.Numberformat.Format = "dd-MM-yyyy"; // Repair Date
                worksheet.Cells[$"X2:X{totalRows}"].Style.Numberformat.Format = "dd-MM-yyyy"; // Repair Date
            }

            // 🔹 Auto-fit all columns first
            if (worksheet.Dimension != null)
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            // 🔹 Add Excel table for better UI
            string lastCol = ExcelCellAddress.GetColumnLetter(headers.Length);
            string tableRange = $"A1:{lastCol}{result.Count + 1}";
            var table = worksheet.Tables.Add(worksheet.Cells[tableRange], "AssetTransferDetails");
            table.TableStyle = OfficeOpenXml.Table.TableStyles.Light8;
            table.ShowHeader = true;
            table.ShowFilter = true;

            return package.GetAsByteArray();
        }
 
        public async Task<Response<string>> TransferAcceptanceDetailsAsync(List<int> ids)
        {
            if (ids == null || ids.Count == 0)
                return new Response<string>(null, false, "No transfer items selected.");

            var detailsTable = new DataTable();
            detailsTable.Columns.Add("Id", typeof(int));

            foreach (var id in ids)
                detailsTable.Rows.Add(id);

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@TransferDetailIds", detailsTable.AsTableValuedParameter("TTTransferDetailIds"));
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);

            var rowsAffected = await connection.ExecuteAsync(
                "SP_AcceptanceTransferDetails",
                queryParameters,
                commandType: CommandType.StoredProcedure
            ).ConfigureAwait(false);

            string message = queryParameters.Get<string>("@Message");
            int status = queryParameters.Get<int>("@Status");
            if (status == 1)
            {
                await _emailNotifier.SendAssetTransferAcceptanceNotificationsAsync(ids);
            }
            // ✅ Return final response
            return new Response<string>(
                data: null,
                succeeded: status == 1,
                message: message
            );
        }

    }
    #endregion


}

