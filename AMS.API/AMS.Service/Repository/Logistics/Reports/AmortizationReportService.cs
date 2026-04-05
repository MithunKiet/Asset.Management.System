using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.Logistics.Amortization;
using AMS.Model.Entities.Logistics.Amortization;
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

namespace AMS.Service.Repository.Logistics.Reports
{
    public class AmortizationReportService(ApplicationDbContext context, IMapper mapper, UtilityService utilityService, IdentityContextDto identityContext) : IAmortizationReportService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IMapper _mapper = mapper;
        private readonly UtilityService _utilityService = utilityService;
        private readonly IdentityContextDto _identityContext = identityContext;
     

        #region private methods
        private IQueryable<AssetAmortizationRequestDetailView> BuildAmortizationFilterQuery(AmortizationParams p, UserDetailDto user)
        {
            var query = _context.V_AssetAmortizationRequestDetails.Where(r => !r.IsDeleted);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.RequestNumber, p.RequestNumber);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.HeaderStatus, p.HeaderStatus);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Department, p.Department);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Organization, p.Organization);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Warehouse, p.Warehouse);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Asset, p.Asset);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.AssetCodePrefix, p.AssetCodePrefix);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Type, p.Type);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Category, p.Category);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.AssetCategory, p.AssetCategory);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Remarks, p.Remarks);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Status, p.Status);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.ApproverName, p.ApproverName);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.ApproverRemarks, p.ApproverRemarks);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.OASCode, p.OASCode);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Vendor, p.Vendor);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.VendorSAPCode, p.VendorSAPCode);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.CreatedName, p.CreatedName);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.PurchaseType, p.PurchaseType);
            if (UserHelper.IsBLM(user))
            {
                var warehouseId = UserHelper.GetUserWarehouseId(context, _identityContext);
                if (warehouseId != default)
                {
                    query = query.Where(record => record.WarehouseId == warehouseId);
                }
            }
            return query;
        }
        private async Task AttachAmortizationInstallmentsAsync(List<AssetAmortizationDetailViewDto> items)
        {


            var detailIds = items.Select(x => x.Id).ToList();

            var allInstallments = await _context.AssetAmortizationInstallments
                .Where(x => detailIds.Contains(x.DetailId) && !x.IsDeleted)
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();

            var groupedDocs = allInstallments
                .GroupBy(x => x.DetailId)
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var item in items)
            {
                if (groupedDocs.TryGetValue(item.Id, out var docs))
                {
                    item.AssetAmortizationInstallments = docs;  // Direct assign — no need AddRange
                }
                else
                {
                    item.AssetAmortizationInstallments = [];
                }
            }
        }
        private async Task AttachAmortizationInstallmentsAsync<T>(List<T> items)
        {
            if (items == null || items.Count == 0)
                return;

            // 🔍 Get Id property
            var idProp = typeof(T).GetProperty("Id");
            var installProp = typeof(T).GetProperty("AssetAmortizationInstallments");

            if (idProp == null || installProp == null)
                throw new Exception($"Type {typeof(T).Name} must have Id and AssetAmortizationInstallments properties.");

            // 🔍 Extract all Ids
            var detailIds = items
                .Select(x => (long)idProp.GetValue(x))
                .ToList();

            // 🔍 Fetch all installments in one query
            var allInstallments = await _context.AssetAmortizationInstallments
                .Where(x => detailIds.Contains(x.DetailId) && !x.IsDeleted)
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();

            // 🔍 Group by DetailId
            var grouped = allInstallments
                .GroupBy(x => x.DetailId)
                .ToDictionary(g => g.Key, g => g.ToList());

            // 🔍 Attach to each item
            foreach (var item in items)
            {
                var id = (long)idProp.GetValue(item);

                if (grouped.TryGetValue(id, out var docs))
                    installProp.SetValue(item, docs);
                else
                    installProp.SetValue(item, new List<AssetAmortizationInstallment>());
            }
        }
        #endregion


        #region public methods
        public async Task<PagedList<AssetAmortizationDetailViewDto>> GetPaginatedAmortizationRequestsAsync(AmortizationParams filter, string userId)
        {
            var user = await _utilityService.GetUserByIdAsync(userId);

            filter.PageIndex = Math.Max(filter.PageIndex, 1);
            filter.PageSize = Math.Max(filter.PageSize, 10);

            var query = BuildAmortizationFilterQuery(filter, user);

            // SORTING
            query = QueryFilterHelper.ApplySorting(query, filter.Sort);

            int totalCount = await query.CountAsync();

            // Pagination first
            var paginatedQuery = query
                .Skip((filter.PageIndex - 1) * filter.PageSize)
                .Take(filter.PageSize);

            // Project to DTO (AutoMapper)
            var dtoList = await _mapper
                .ProjectTo<AssetAmortizationDetailViewDto>(paginatedQuery)
                .ToListAsync(); // MATERIALIZE HERE

            // Now attach installments
            await AttachAmortizationInstallmentsAsync(dtoList);

            return new PagedList<AssetAmortizationDetailViewDto>(
                dtoList,
                totalCount,
                filter.PageIndex,
                filter.PageSize
            );
        }
        public async Task<byte[]> AmortizationExcelExportAsync(AmortizationParams @params)
        {
            var user = await _utilityService.GetUserByIdAsync(_identityContext.UserId.ToString());

            var query = BuildAmortizationFilterQuery(@params, user)
                            .OrderByDescending(r => r.Id);

            var assets = await query.ToListAsync();

            // Map to Export DTO
            var amortizationData = _mapper.Map<List<ExcelAmortizationReportDto>>(assets);
            await AttachAmortizationInstallmentsAsync(amortizationData);

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Amortization Report");

            // FINAL HEADERS
            string[] headers = [
                "Request Number", "Request Date", "Purchase Type", "Has Quotation",
                "Has PO", "Moved To Inventory?", "Status", "Asset", "Type",
                "Quantity", "Remarks", "Organization", "Department", "Warehouse",
                "Approver Name", "Approval Date", "Approver Remarks", "OAS Code",
                "Vendor", "Amount (₹)", "Installment Count", "Workday ID",
                "Created By"
            ];

            // Write Header Row
            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cells[1, i + 1].Value = headers[i];
                worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                worksheet.Cells[1, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                worksheet.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Gray);
                worksheet.Cells[1, i + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            // Write Data Rows
            int row = 2;
            foreach (var item in amortizationData)
            {
                worksheet.Cells[row, 1].Value = item.RequestNumber;
                worksheet.Cells[row, 2].Value = item.RequestDate.ToString("dd-MM-yyyy");
                worksheet.Cells[row, 3].Value = item.PurchaseType;
                worksheet.Cells[row, 4].Value = item.HasQuotationDocuments ? "Yes" : "No";
                worksheet.Cells[row, 5].Value = item.HasPurchaseOrderDocuments ? "Yes" : "No";
                worksheet.Cells[row, 6].Value = item.IsMovedToInventory ? "Yes" : "No";
                worksheet.Cells[row, 7].Value = item.Status;
                worksheet.Cells[row, 8].Value = item.Asset;
                worksheet.Cells[row, 9].Value = item.Type;
                worksheet.Cells[row, 10].Value = item.Quantity;
                worksheet.Cells[row, 11].Value = item.Remarks;
                worksheet.Cells[row, 12].Value = item.Organization;
                worksheet.Cells[row, 13].Value = item.Department;
                worksheet.Cells[row, 14].Value = item.Warehouse;
                worksheet.Cells[row, 15].Value = item.ApproverName;
                worksheet.Cells[row, 16].Value = item.ApprovalDate?.ToString("dd-MM-yyyy") ?? "N/A";
                worksheet.Cells[row, 17].Value = item.ApproverRemarks;
                worksheet.Cells[row, 18].Value = item.OASCode;
                worksheet.Cells[row, 19].Value = item.Vendor;
                worksheet.Cells[row, 20].Value = item.Amount;
                worksheet.Cells[row, 21].Value = item.AssetAmortizationInstallments != null && item.AssetAmortizationInstallments.Count > 0 ? $"{item.AssetAmortizationInstallments.Count}/{item.Installment}" : "";

                worksheet.Cells[row, 22].Value = item.WorkdayId;
                worksheet.Cells[row, 23].Value = item.CreatedName;

                row++;
            }

            // Auto Fit
            if (worksheet.Dimension != null)
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();


            // Date Formatting
            if (amortizationData.Any())
            {
                int totalRows = amortizationData.Count + 1;

                worksheet.Cells[$"B2:B{totalRows}"].Style.Numberformat.Format = "dd-MM-yyyy"; // Request Date
                worksheet.Cells[$"P2:P{totalRows}"].Style.Numberformat.Format = "dd-MM-yyyy"; // Approval Date
            }

            // Add Table Format
            string lastColumnLetter = worksheet.Cells[1, headers.Length].Address[..^1];
            string tableRange = $"A1:{lastColumnLetter}{amortizationData.Count + 1}";
            var table = worksheet.Tables.Add(worksheet.Cells[tableRange], "AmortizationReportTable");
            table.TableStyle = OfficeOpenXml.Table.TableStyles.Light8;
            table.ShowFilter = true;

            return package.GetAsByteArray();
        }
        #endregion

    }
}
