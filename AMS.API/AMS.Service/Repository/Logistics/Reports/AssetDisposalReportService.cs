using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.Logistics.Amortization;
using AMS.Model.Dto.Logistics.Disposal;
using AMS.Model.Dto.Logistics.RepairMaintenance;
using AMS.Model.Dto.Logistics.Transfer;
using AMS.Model.Entities.Logistics.Disposal;
using AMS.Model.Entities.Views.Logistics.Disposal;
using AMS.Model.Entities.Views.Logistics.RepairMaintenance;
using AMS.Model.Helper;
using AMS.Model.Pagging.Logistics;
using AMS.Model.Response;
using AMS.Service.Helper;
using AMS.Service.IRepository.Logistics;
using AMS.Service.IRepository.Logistics.Reports;
using AMS.Service.Notifications.Logistics;
using AutoMapper;
using Dapper;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Data;
using System.Linq;

namespace AMS.Service.Repository.Logistics.Reports
{
    public class AssetDisposalReportService
         (IConfiguration config, IdentityContextDto identityContext, DisposalEmailNotifier emailNotifier,
         ApplicationDbContext context, ILogger<AssetDisposalReportService> logger, UtilityService utilityService, IMapper mapper) : IAssetDisposalReportService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IConfiguration _config = config;
        private readonly IdentityContextDto _identityContext = identityContext;
        private readonly DisposalEmailNotifier _emailNotifier = emailNotifier;
        private readonly ILogger<AssetDisposalReportService> _logger = logger;
        private readonly UtilityService _utilityService = utilityService;
        private readonly IMapper _mapper = mapper;



        #region private methods
        private async Task<List<ViewAssetDisposalDetailsDto>> FetchFilteredDisposalReportAsync(DisposalRequestFilterDto filter)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@FromDate", filter.FromDate);
            queryParameters.Add("@ToDate", filter.ToDate);
            queryParameters.Add("@Status", filter.Status == "All" ? null : filter.Status);
            queryParameters.Add("@SearchText", filter.SearchTxt);
            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();
            var result = await connection.QueryAsync<ViewAssetDisposalDetailsDto>(
                "SP_AssetDisposalReport",
                queryParameters,
                commandType: CommandType.StoredProcedure
            );
            return [.. result];
        }

        private IQueryable<AssetDisposalRequestDetailView> BuildDisposalFilterQuery(DisposalParams p, UserDetailDto user)
        {
            var query = _context.V_AssetDisposalRequestDetails
                                .Where(r => !r.IsDeleted);
            // 🔹 Text Filters
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.RequestNumber, p.RequestNumber);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.RequesterName, p.RequesterName);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.RequesterWorkdayId, p.RequesterWorkdayId);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.WarehouseName, p.WarehouseName);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Asset, p.Asset);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.AcquisitionType, p.AcquisitionType);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.SerialNumber, p.SerialNumber);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Branch, p.Branch);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Model, p.Model);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Status, p.Status);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Problem, p.Problem);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Part, p.Part);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Repairable, p.Repairable);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Remarks, p.Remarks);
            // 🔹 Numeric Filters
             

            // 🔹 Boolean Filters
           
            // 🔹 Date Filters
            if (p.RequestDate != default)
                query = query.Where(r => r.RequestDate.Date == p.RequestDate.Value.Date);

            if (p.InspectionDate != default)
                query = query.Where(r => r.InspectionDate.HasValue &&
                                         r.InspectionDate.Value.Date == p.InspectionDate.Value.Date);

            
            // 🔹 BLM Warehouse Filter
            if (UserHelper.IsBLM(user))
            {
                var warehouseId = UserHelper.GetUserWarehouseId(_context, _identityContext);

                if (warehouseId != default)
                {
                    query = query.Where(r => r.WarehouseId == warehouseId);
                }
            }

            return query;
        }


        #endregion

        #region public methods
        public async Task<Response<List<ViewAssetDisposalDetailsDto>>> FetchAssetDisposalReportAsync(DisposalRequestFilterDto filter)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@LoggedUserId", _identityContext.UserId);
            queryParameters.Add("@FromDate", filter.FromDate);
            queryParameters.Add("@ToDate", filter.ToDate);
            queryParameters.Add("@SearchText", filter.SearchTxt);
            queryParameters.Add("@Status", filter.Status == "All" ? null : filter.Status);
            await using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();
            var result = await connection.QueryAsync<ViewAssetDisposalDetailsDto>(
                "SP_AssetDisposalReport",
                queryParameters,
                commandType: CommandType.StoredProcedure
            );
            return new Response<List<ViewAssetDisposalDetailsDto>>([.. result], result.Any(), result.Any() ? "Data fetched successfully." : "No records found.");
        }

        public async Task<byte[]> ExportDisposalReportAsync(DisposalRequestFilterDto filter)
        {
            // 🔹 Fetch filtered data
            var result = await FetchFilteredDisposalReportAsync(filter);

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Asset Inventory");

            string[] headers = {
                "Request Number", "Request Date", "Requester Name", "Workday ID", "Warehouse Name",
                "Asset", "Acquisition Type", "Serial Number", "Branch", "Model",
                 "Status", "Inspection Date", "Problem","Part" ,"Is Non Repairable",
                "Remarks"
            };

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
                worksheet.Cells[row, 3].Value = item.RequesterName;
                worksheet.Cells[row, 4].Value = item.RequesterWorkdayId;
                worksheet.Cells[row, 5].Value = item.WarehouseName;
                worksheet.Cells[row, 6].Value = item.Asset;
                worksheet.Cells[row, 7].Value = item.AcquisitionType;
                worksheet.Cells[row, 8].Value = item.SerialNumber;
                worksheet.Cells[row, 9].Value = item.Branch;
                worksheet.Cells[row, 10].Value = item.Model;
                worksheet.Cells[row, 11].Value = item.Status;
                worksheet.Cells[row, 12].Value = item.InspectionDate;
                worksheet.Cells[row, 13].Value = item.Problem;
                worksheet.Cells[row, 14].Value = item.Part;
                worksheet.Cells[row, 15].Value = item.IsNonRepairable.Value ? "Yes" : "No";
                worksheet.Cells[row, 16].Value = item.Remarks;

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
            worksheet.Column(14).Width = 25; // Q → Part
            worksheet.Column(16).Width = 45; // R → Remarks
            worksheet.Column(17).Style.WrapText = true;
            worksheet.Column(18).Style.WrapText = true;
            // 🔹 Add Excel table for better UI
            string lastCol = ExcelCellAddress.GetColumnLetter(headers.Length);
            string tableRange = $"A1:{lastCol}{result.Count + 1}";
            var table = worksheet.Tables.Add(worksheet.Cells[tableRange], "DisposalReportTable");
            table.TableStyle = OfficeOpenXml.Table.TableStyles.Light8;
            table.ShowFilter = true;

            return package.GetAsByteArray();
        }



        public async Task<PagedList<AssetDisposalRequestDetailViewDto>> GetPaginatedDisposalRequestsAsync(DisposalParams filter)
        {
            var user = await _utilityService.GetUserByIdAsync(_identityContext.UserId.ToString());

            filter.PageIndex = Math.Max(filter.PageIndex, 1);
            filter.PageSize = Math.Max(filter.PageSize, 10);

            var query = BuildDisposalFilterQuery(filter, user);

            // SORTING
            query = QueryFilterHelper.ApplySorting(query, filter.Sort);

            int totalCount = await query.CountAsync();

            // Pagination first
            var paginatedQuery = query
                .Skip((filter.PageIndex - 1) * filter.PageSize)
                .Take(filter.PageSize);

            // Project to DTO (AutoMapper)
            var dtoList = await _mapper
                .ProjectTo<AssetDisposalRequestDetailViewDto>(paginatedQuery)
                .ToListAsync(); // MATERIALIZE HERE

            // Now attach installments
             

            return new PagedList<AssetDisposalRequestDetailViewDto>(
                dtoList,
                totalCount,
                filter.PageIndex,
                filter.PageSize
            );
        }

        public async Task<byte[]> DisposalExcelExportAsync(DisposalParams @params)
        {
            var user = await _utilityService.GetUserByIdAsync(_identityContext.UserId.ToString());

            var query = BuildDisposalFilterQuery(@params, user)
                            .OrderByDescending(r => r.Id);

            var items = await query.ToListAsync();

            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Disposal Report");

            // EXACT FINAL HEADERS (18 columns)
            string[] headers =
            [
        "Request Number", "Request Date", "OAS Code",
        "Requester Name", "Workday ID", "Warehouse",
        "Asset", "Acquisition Type", "Serial Number",
        "Branch", "Model", "Status", "Stage",
        "Inspection Date", "Problem", "Part",
        "Repairable?", "Remarks"
    ];

            // Write Headers
            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cells[1, i + 1].Value = headers[i];
                ws.Cells[1, i + 1].Style.Font.Bold = true;
                ws.Cells[1, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                ws.Cells[1, i + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            // Write Data (18 columns exact)
            int row = 2;
            foreach (var item in items)
            {
                ws.Cells[row, 1].Value = item.RequestNumber;
                ws.Cells[row, 2].Value = item.RequestDate.ToString("dd-MM-yyyy");
                ws.Cells[row, 3].Value = item.OASCode;

                ws.Cells[row, 4].Value = item.RequesterName;
                ws.Cells[row, 5].Value = item.RequesterWorkdayId;
                ws.Cells[row, 6].Value = item.WarehouseName;

                ws.Cells[row, 7].Value = item.Asset;
                ws.Cells[row, 8].Value = item.AcquisitionType;
                ws.Cells[row, 9].Value = item.SerialNumber;

                ws.Cells[row, 10].Value = item.Branch;
                ws.Cells[row, 11].Value = item.Model;

                ws.Cells[row, 12].Value = item.Status;
                ws.Cells[row, 13].Value = item.StageName;

                ws.Cells[row, 14].Value = item.InspectionDate?.ToString("dd-MM-yyyy");
                ws.Cells[row, 15].Value = item.Problem;
                ws.Cells[row, 16].Value = item.Part;

                ws.Cells[row, 17].Value = item.Repairable;   // Repairable? only
                ws.Cells[row, 18].Value = item.Remarks;

                row++;
            }

            // AutoFit
            if (ws.Dimension != null)
                ws.Cells[ws.Dimension.Address].AutoFitColumns();

            return package.GetAsByteArray();
        }
        #endregion
    }
}
