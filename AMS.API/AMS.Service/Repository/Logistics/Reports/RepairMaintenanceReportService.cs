using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.Logistics.Amortization;
using AMS.Model.Dto.Logistics.RepairMaintenance;
using AMS.Model.Entities.Logistics.Amortization;
using AMS.Model.Entities.Logistics.RepairMaintenance;
using AMS.Model.Entities.Views.Logistics.RepairMaintenance;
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Repository.Logistics.Reports
{
    public class RepairMaintenanceReportService(ApplicationDbContext context, IMapper mapper, UtilityService utilityService, IdentityContextDto identityContext): IRepairMaintenanceReportService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IMapper _mapper = mapper;
        private readonly UtilityService _utilityService = utilityService;
        private readonly IdentityContextDto _identityContext = identityContext;

        #region private methods
        private IQueryable<AssetRepairMaintenanceItemView> BuildRepairMaintenanceFilterQuery(RepairMaintenanceParam p, UserDetailDto user)
        {
            var query = _context.V_AssetRepairMaintenanceItem
                                .Where(r => !r.IsDeleted);

            // 🔹 Text Filters
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.RequestNumber, p.RequestNumber);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.RequesterName, p.RequesterName);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.WarehouseName, p.WarehouseName);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Asset, p.Asset);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.AcquisitionType, p.AcquisitionType);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.SerialNumber, p.SerialNumber);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Branch, p.Branch);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Model, p.Model);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Problem, p.Problem);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Status, p.Status);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.RepairStatus, p.RepairStatus);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Part, p.Part);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Remarks, p.Remarks);

            // 🔹 Date Filters (if provided)
            if (p.RequestDate != default)
                query = query.Where(r => r.RequestDate.Date == p.RequestDate.Value.Date);

            if (p.InspectionDate != default)
                query = query.Where(r => r.InspectionDate == p.InspectionDate.Value.Date);

            if (p.RepairDate != default)
                query = query.Where(r => r.RepairDate == p.RepairDate.Value.Date);

            // 🔹 Decimal filter
            if (p.RepairCost > 0)
                query = query.Where(r => r.RepairCost == p.RepairCost);

            if (p.IsActive.HasValue)
            {
                query = query.Where(r => r.IsActive == p.IsActive.Value);
            }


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
        public async Task<PagedList<AssetRepairMaintenanceItemViewDto>> GetPaginatedRepairMaintenanceAsync(RepairMaintenanceParam filter)
        {
            var user = await _utilityService.GetUserByIdAsync(_identityContext.UserId.ToString());

            filter.PageIndex = Math.Max(filter.PageIndex, 1);
            filter.PageSize = Math.Max(filter.PageSize, 10);

            var query = BuildRepairMaintenanceFilterQuery(filter, user);

            // SORTING
            query = QueryFilterHelper.ApplySorting(query, filter.Sort);

            int totalCount = await query.CountAsync();

            // Pagination first
            var paginatedQuery = query
                .Skip((filter.PageIndex - 1) * filter.PageSize)
                .Take(filter.PageSize);

            // Project to DTO (AutoMapper)
            var dtoList = await _mapper
                .ProjectTo<AssetRepairMaintenanceItemViewDto>(paginatedQuery)
                .ToListAsync(); // MATERIALIZE HERE



            return new PagedList<AssetRepairMaintenanceItemViewDto>(
                dtoList,
                totalCount,
                filter.PageIndex,
                filter.PageSize
            );
        }
        public async Task<byte[]> RepairMaintenanceExcelExportAsync(RepairMaintenanceParam filter)
        {
            var user = await _utilityService.GetUserByIdAsync(_identityContext.UserId.ToString());

            var query = BuildRepairMaintenanceFilterQuery(filter, user)
                        .OrderByDescending(r => r.Id);

            var repairMaintenanceData = await query.ToListAsync();

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Repair Maintenance Report");

            // FINAL HEADERS (According to your list)
            string[] headers =
                ["Request Number","Request Date","Requester Name","Warehouse Name","Asset","Acquisition Type",
                "Serial Number","Branch","Model","Problem","Status","Inspection Date","Is Non-Repairable?",
                "Repair Status","Repair Date","Repair Cost (₹)","Part","Remarks","Is Active?"];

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

            foreach (var item in repairMaintenanceData)
            {
                worksheet.Cells[row, 1].Value = item.RequestNumber;
                worksheet.Cells[row, 2].Value = item.RequestDate.ToString("dd-MM-yyyy");
                worksheet.Cells[row, 3].Value = item.RequesterName;
                worksheet.Cells[row, 4].Value = item.WarehouseName;
                worksheet.Cells[row, 5].Value = item.Asset;
                worksheet.Cells[row, 6].Value = item.AcquisitionType;
                worksheet.Cells[row, 7].Value = item.SerialNumber;
                worksheet.Cells[row, 8].Value = item.Branch;
                worksheet.Cells[row, 9].Value = item.Model;
                worksheet.Cells[row, 10].Value = item.Problem;
                worksheet.Cells[row, 11].Value = item.Status;
                worksheet.Cells[row, 12].Value = item.InspectionDate?.ToString("dd-MM-yyyy");
                worksheet.Cells[row, 13].Value = item.IsNonRepairable ? "Yes" : "No";
                worksheet.Cells[row, 14].Value = item.RepairStatus;
                worksheet.Cells[row, 15].Value = item.RepairDate?.ToString("dd-MM-yyyy");
                worksheet.Cells[row, 16].Value = item.RepairCost;
                worksheet.Cells[row, 17].Value = item.Part;
                worksheet.Cells[row, 18].Value = item.Remarks;
                worksheet.Cells[row, 19].Value = item.IsActive ? "Yes" : "No";

                row++;
            }

            // Auto Fit Columns
            if (worksheet.Dimension != null)
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Date formatting
            if (repairMaintenanceData.Any())
            {
                int totalRows = repairMaintenanceData.Count + 1;

                worksheet.Cells[$"B2:B{totalRows}"].Style.Numberformat.Format = "dd-MM-yyyy"; // Request Date
                worksheet.Cells[$"L2:L{totalRows}"].Style.Numberformat.Format = "dd-MM-yyyy"; // Inspection Date
                worksheet.Cells[$"O2:O{totalRows}"].Style.Numberformat.Format = "dd-MM-yyyy"; // Repair Date
            }

            // Add Table Style
            string lastColumnLetter = worksheet.Cells[1, headers.Length].Address[..^1];
            string tableRange = $"A1:{lastColumnLetter}{repairMaintenanceData.Count + 1}";
            var table = worksheet.Tables.Add(worksheet.Cells[tableRange], "RepairMaintenanceReportTable");
            table.TableStyle = OfficeOpenXml.Table.TableStyles.Light8;
            table.ShowFilter = true;

            return package.GetAsByteArray();
        }
        #endregion

    }
}
