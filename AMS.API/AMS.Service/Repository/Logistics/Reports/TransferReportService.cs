using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.Logistics.Amortization;
using AMS.Model.Dto.Logistics.RepairMaintenance;
using AMS.Model.Dto.Logistics.Transfer;
using AMS.Model.Entities.Logistics.Amortization;
using AMS.Model.Entities.Views.Logistics.RepairMaintenance;
using AMS.Model.Entities.Views.Logistics.TransferAsset;
using AMS.Model.Enums;
using AMS.Model.Helper;
using AMS.Model.Pagging.Logistics;
using AMS.Service.Helper;
using AMS.Service.Helper.Excel;
using AMS.Service.IRepository.Logistics.Reports;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using AMS.Model.Response;

namespace AMS.Service.Repository.Logistics.Reports
{
    public class TransferReportService(ApplicationDbContext context, IMapper mapper, UtilityService utilityService, IdentityContextDto identityContext) : ITransferReportService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IMapper _mapper = mapper;
        private readonly UtilityService _utilityService = utilityService;
        private readonly IdentityContextDto _identityContext = identityContext;

        #region private methods
        private IQueryable<TransferDetailsView> BuildTransferReportFilterQuery(TransferReportParams p, UserDetailDto user)
        {
            var query = _context.V_TransferDetails
                                .Where(r => !r.IsDeleted);

            // 🔹 Text Filters
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.RequestNumber, p.RequestNumber);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.HeaderStatus, p.HeaderStatus);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Asset, p.Asset);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Brand, p.Brand);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Model, p.Model);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.AdminAssetCode, p.AdminAssetCode);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.DepartmentAssetCode, p.DepartmentAssetCode);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.SerialNumber, p.SerialNumber);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.SAPCode, p.SAPCode);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.FromWarehouseName, p.FromWarehouseName);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.FromWarehousePlantCode, p.FromWarehousePlantCode);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.ToWarehouseName, p.ToWarehouseName);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.ToWarehousePlantCode, p.ToWarehousePlantCode);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.ApproverName, p.ApproverName);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.LRNumber, p.LRNumber);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.InvoiceOrChallanNo, p.InvoiceOrChallanNo);
            //query = QueryFilterHelper.ApplyTextFilter(query, r => r.DocumentName, p.DocumentName);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Remarks, p.Remarks);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Status, p.Status);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.RequesterName, p.RequesterName);
            // 🔹 Date Filters (if provided)
            if (p.RequestDate != default)
                query = query.Where(r => r.RequestDate == p.RequestDate.Value.Date);

            if (p.ApprovalDate != default)
                query = query.Where(r => r.ApprovalDate == p.ApprovalDate.Value.Date);

            if (p.LRDate != default)
                query = query.Where(r => r.LRDate == p.LRDate.Value.Date);

            // 🔹 Decimal filter
            if (p.AcceptanceDate != default)
                query = query.Where(r => r.AcceptanceDate == p.AcceptanceDate.Value.Date);

            // 🔹 BLM Warehouse Filter
            if (UserHelper.IsBLM(user))
            {
                var warehouseId = UserHelper.GetUserWarehouseId(_context, _identityContext);

                if (warehouseId != default)
                {
                    query = query.Where(r => r.FromWarehouseId == warehouseId);
                }
            }

            return query;
        }
        #endregion

        #region public methods
        public async Task<PagedList<TransferReportViewDto>> GetPaginatedTransferReportRequestsAsync(TransferReportParams filter)
        {
            var user = await _utilityService.GetUserByIdAsync(_identityContext.UserId.ToString());

            filter.PageIndex = Math.Max(filter.PageIndex, 1);
            filter.PageSize = Math.Max(filter.PageSize, 10);

            var query = BuildTransferReportFilterQuery(filter, user);

            // SORTING
            query = QueryFilterHelper.ApplySorting(query, filter.Sort);

            int totalCount = await query.CountAsync();

            // Pagination first
            var paginatedQuery = query
                .Skip((filter.PageIndex - 1) * filter.PageSize)
                .Take(filter.PageSize);

            // Project to DTO (AutoMapper)
            var dtoList = await _mapper
                .ProjectTo<TransferReportViewDto>(paginatedQuery)
                .ToListAsync();



            return new PagedList<TransferReportViewDto>(
                dtoList,
                totalCount,
                filter.PageIndex,
                filter.PageSize
            );
        }
        public async Task<byte[]> TransferReportExcelExportAsync(TransferReportParams filter)
        {
            var user = await _utilityService.GetUserByIdAsync(_identityContext.UserId.ToString());

            var query = BuildTransferReportFilterQuery(filter, user);
            query = QueryFilterHelper.ApplySorting(query, filter.Sort);


            var transferRreportData = await query.ToListAsync();

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Transfer Report");

            // FINAL HEADERS (According to your list)
            string[] headers =
                ["Request Number","Request Date","Header Status","Asset","Brand","Model",
                "Admin Asset Code","Department Asset Code","Serial Number","SAP Code","From Warehouse","Warehouse Plant Code",
                "To Warehouse","To Warehouse Plant Code","Approver","Approval Date","LR Number","LR Date","Invoice/Challan No","Remarks",
                 "Status","Acceptance Date","Requester"];

            // Write headers
            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cells[1, i + 1].Value = headers[i];
                worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                worksheet.Cells[1, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                worksheet.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Silver);
                worksheet.Cells[1, i + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            // Write data rows
            int row = 2;

            foreach (var item in transferRreportData)
            {
                worksheet.Cells[row, 1].Value = item.RequestNumber;
                worksheet.Cells[row, 2].Value = item.RequestDate?.ToString("dd-MM-yyyy");
                worksheet.Cells[row, 3].Value = item.HeaderStatus;
                worksheet.Cells[row, 4].Value = item.Asset;
                worksheet.Cells[row, 5].Value = item.Brand;
                worksheet.Cells[row, 6].Value = item.Model;
                worksheet.Cells[row, 7].Value = item.AdminAssetCode;
                worksheet.Cells[row, 8].Value = item.DepartmentAssetCode;
                worksheet.Cells[row, 9].Value = item.SerialNumber;
                worksheet.Cells[row, 10].Value = item.SAPCode;
                worksheet.Cells[row, 11].Value = item.FromWarehouseName;
                worksheet.Cells[row, 12].Value = item.FromWarehousePlantCode;
                worksheet.Cells[row, 13].Value = item.ToWarehouseName;
                worksheet.Cells[row, 14].Value = item.ToWarehousePlantCode;
                worksheet.Cells[row, 15].Value = item.ApproverName;
                worksheet.Cells[row, 16].Value = item.ApprovalDate?.ToString("dd-MM-yyyy");
                worksheet.Cells[row, 17].Value = item.LRNumber;
                worksheet.Cells[row, 18].Value = item.LRDate?.ToString("dd-MM-yyyy");
                worksheet.Cells[row, 19].Value = item.InvoiceOrChallanNo;
                worksheet.Cells[row, 20].Value = item.Remarks;
                worksheet.Cells[row, 21].Value = item.Status;
                worksheet.Cells[row, 22].Value = item.AcceptanceDate?.ToString("dd-MM-yyyy");
                worksheet.Cells[row, 23].Value = item.RequesterName;
                row++;
            }

            // Auto Fit Columns
            if (worksheet.Dimension != null)
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Date formatting
            if (transferRreportData.Any())
            {
                int totalRows = transferRreportData.Count + 1;

                worksheet.Cells[$"B2:B{totalRows}"].Style.Numberformat.Format = "dd-MM-yyyy"; // Request Date
                worksheet.Cells[$"L2:L{totalRows}"].Style.Numberformat.Format = "dd-MM-yyyy"; // Inspection Date
                worksheet.Cells[$"O2:O{totalRows}"].Style.Numberformat.Format = "dd-MM-yyyy"; // Repair Date
            }

            // Add Table Style
            string lastColumnLetter = worksheet.Cells[1, headers.Length].Address[..^1];
            string tableRange = $"A1:{lastColumnLetter}{transferRreportData.Count + 1}";
            var table = worksheet.Tables.Add(worksheet.Cells[tableRange], "TransferReportTable");
            table.TableStyle = OfficeOpenXml.Table.TableStyles.Light8;
            table.ShowFilter = true;

            return package.GetAsByteArray();
        }
        #endregion


    }
}
