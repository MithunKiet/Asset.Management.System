using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.Exports;
using AMS.Model.Dto.ViewDto.Asset;
using AMS.Model.Entities.Views.Asset;
using AMS.Model.Enums;
using AMS.Model.Pagging;
using AMS.Service.Helper.Extension;
using AMS.Service.Repository;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace AMS.Service.Helper.Excel
{
    public class AssetInventoryExportService(ApplicationDbContext context, IMapper mapper, UtilityService utilityService, IdentityContextDto identityContext)
    {
        #region Fields
        private readonly ApplicationDbContext _context = context;
        private readonly IMapper _mapper = mapper;
        private readonly UtilityService _utilityService = utilityService;
        private readonly IdentityContextDto _identityContext = identityContext;
        #endregion

        #region Inventory Query
        public IQueryable<ViewAssetInventory> BuildFilteredAssetInventoryQuery(AssetInventoryParams inventoryParams, UserDetailDto user)
        {
            var query = _context.V_AssetInventories.Where(r => !r.IsDeleted)
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.OwnershipCode) || r.OwnershipCode == inventoryParams.OwnershipCode)
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.AcquisitionType) || r.AcquisitionType.Contains(inventoryParams.AcquisitionType))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Region) || r.Region.Contains(inventoryParams.Region))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Warehouse) || r.Warehouse.Contains(inventoryParams.Warehouse))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Vendor) || r.Vendor.Contains(inventoryParams.Vendor))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.SAPCode) || r.SAPCode.Contains(inventoryParams.SAPCode))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.AdminAssetCode) || r.AdminAssetCode.Contains(inventoryParams.AdminAssetCode))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.DepartmentAssetCode) || r.DepartmentAssetCode.Contains(inventoryParams.DepartmentAssetCode))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.OASCode) || r.OASCode.Contains(inventoryParams.OASCode))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.AssetStatus) || r.AssetStatus.Contains(inventoryParams.AssetStatus))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.UsageStatus) || r.UsageStatus.Contains(inventoryParams.UsageStatus))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.AssetCondition) || r.AssetCondition.Contains(inventoryParams.AssetCondition))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Asset) || r.Asset.Contains(inventoryParams.Asset))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Branch) || r.Branch.Contains(inventoryParams.Branch))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Location) || r.Location.Contains(inventoryParams.Location))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Department) || r.Department.Trim().ToLower() == inventoryParams.Department.Trim().ToLower())
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.WorkdayId) || r.WorkdayId.Contains(inventoryParams.WorkdayId))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.EmployeeCode) || r.EmployeeCode.Contains(inventoryParams.EmployeeCode))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.LastAssignedUser) || r.LastAssignedUser.Contains(inventoryParams.LastAssignedUser))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Email) || r.Email.Contains(inventoryParams.Email))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.HRPosition) || r.HRPosition.Contains(inventoryParams.HRPosition))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.ContactNumber) || r.ContactNumber.Contains(inventoryParams.ContactNumber))
                .Where(r => !inventoryParams.AllocatedDate.HasValue || r.AllocatedDate == inventoryParams.AllocatedDate)
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.PreviouslyUser) || r.PreviouslyUser.Contains(inventoryParams.PreviouslyUser))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Brand) || r.Brand.Contains(inventoryParams.Brand))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Model) || r.Model.Contains(inventoryParams.Model))
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.SerialNumber) || r.SerialNumber.Contains(inventoryParams.SerialNumber))
                .Where(r => !inventoryParams.PurchaseDate.HasValue || r.PurchaseDate == inventoryParams.PurchaseDate)
                .Where(r => !inventoryParams.OriginalValue.HasValue || r.OriginalValue == inventoryParams.OriginalValue)
                .Where(r => !inventoryParams.Warranty.HasValue || r.Warranty == inventoryParams.Warranty)
                .Where(r => string.IsNullOrWhiteSpace(inventoryParams.Remark) || r.Remark.Contains(inventoryParams.Remark))
                .Where(r => !inventoryParams.CreatedDate.HasValue || r.CreatedDate == inventoryParams.CreatedDate);

            query = ApplyRoleBasedFilters(query);
            if (inventoryParams.IsDisposedOnly.HasValue)
            {
                query = query.Where(r =>
                    inventoryParams.IsDisposedOnly.Value ? r.AssetCondition == "Disposed" : r.AssetCondition != "Disposed"
                );
            }
            if (inventoryParams.IsEndOfLifeOnly.HasValue)
            {
                if (inventoryParams.IsEndOfLifeOnly.Value)
                {
                    query = query.Where(r => r.EndOfLifeFlag == 1);
                }
            }
            if (_identityContext.OrganizationId == 1 && _identityContext.DepartmentId == 14)
            {
                query = query.Where(r => r.IsITAsset);
            }

            if (!_identityContext.Roles.Contains("BLM"))
                query = query.Where(r => r.OwnershipCode != OwnershipType.CarryingAndForwardingAgent.GetDisplayName());

            return query;
        }
        #endregion

        #region Role-Based Filters

        private IQueryable<ViewAssetInventory> ApplyRoleBasedFilters(IQueryable<ViewAssetInventory> query)
        {
            if (query == null) throw new ArgumentNullException(nameof(query));

            var user = _utilityService.GetUserById(_identityContext.UserId.ToString());
            if (user == null) throw new InvalidOperationException("User not found.");

            // Organization filter
            if (!IsSystemAdmin(user))
            {
                query = query.Where(record => record.OrganizationId == user.OrganizationId);
            }

            // Department filter
            if (!HasAnyAdminRole(user))
            {
                query = query.Where(record => record.DepartmentId == user.DepartmentId);
            }

            // Logistics filter
            if (IsLogisticsUser())
            {
                query = query.Where(record => record.DepartmentId == _identityContext.DepartmentId);
            }

            // BLM filter
            if (UserHelper.IsBLM(user))
            {
                var warehouseId = GetUserWarehouseId();
                if (warehouseId != default)
                {
                    query = query.Where(record => record.WarehouseId == warehouseId);
                }
            }

            return query;
        }

        private static bool IsSystemAdmin(UserDetailDto user) =>
            user.Roles.Contains(RoleNames.SystemAdministrator.ToString());

        private static bool HasAnyAdminRole(UserDetailDto user) =>
            user.Roles.Contains(RoleNames.Admin.ToString()) ||
            user.Roles.Contains(RoleNames.SuperAdmin.ToString()) ||
            user.Roles.Contains(RoleNames.ProtectedUser.ToString());

        private bool IsLogisticsUser()
        {
            var departmentName = _context.V_AspNetUsers
                .Where(u => u.Id == _identityContext.UserId)
                .Select(u => u.DepartmentName)
                .FirstOrDefault();

            return departmentName == DepartmentNames.Logistics;
        }

        private int GetUserWarehouseId() =>
            _context.UserWarehouseMappings
                .Where(w => w.UserId == _identityContext.UserId)
                .Select(w => w.WarehouseId)
                .FirstOrDefault();

        private static class DepartmentNames
        {
            public const string Logistics = "Logistics";
        }

        #endregion

        #region Reports

        public async Task<List<AssetDepreciationDetailDto>> GetAssetDepreciationReportAsync(DateOnly asOfDate)
        {
            var dateTime = asOfDate.ToDateTime(TimeOnly.MinValue);

            return await _context.AssetDepreciationDetails
                .FromSqlInterpolated($"SELECT * FROM dbo.fn_GetAssetDepreciationReport({dateTime})")
                .ToListAsync();
        }

        #endregion

        #region Export - IT Assets
      
        public async Task<byte[]> ExportITAssetInventoryAsync(AssetInventoryParams inventoryParams)
        {
            var user = await _utilityService.GetUserByIdAsync(
                _identityContext.UserId.ToString());

            var query = BuildFilteredAssetInventoryQuery(inventoryParams, user)
                            .OrderByDescending(r => r.Id);

            var assets = await query.ToListAsync();

            var asOfDate = DateOnly.FromDateTime(DateTime.UtcNow);

            var viewAssetInventories =
                _mapper.Map<List<ExcelAssetInventoryDto>>(assets);

            var depreciationReport =
                await GetAssetDepreciationReportAsync(asOfDate);

            var depreciationDict = depreciationReport
                .GroupBy(d => d.AssetInventoryId)
                .ToDictionary(g => g.Key, g => g.First());

            foreach (var item in viewAssetInventories)
            {
                if (item?.Id != null &&
                    depreciationDict.TryGetValue(item.Id, out var dep))
                {
                    item.UsefulLifeYears = dep.UsefulLifeYears;
                    item.OriginalValue = dep.OriginalValue.Value;
                    item.PurchaseDate = dep.PurchaseDate;
                    item.DepreciableAmount = dep.DepreciableAmount;
                    item.ScrapValue = dep.ScrapValue;
                    item.CurrentDate = dep.CurrentDate;
                    item.UsedLifeDays = dep.UsedLifeDays;
                    item.TotalUsefulLifeDays = dep.TotalUsefulLifeDays;
                    item.PerDayDepreciation = dep.PerDayDepreciation;
                    item.TotalDepreciation = dep.TotalDepreciation;
                    item.WrittenDownValue = dep.WrittenDownValue;
                    item.MaxWrittenDownOrScrapValue = dep.MaxWrittenDownOrScrapValue;
                }
            }

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Asset Inventory");

            // ======================================================
            // ✅ SINGLE SOURCE OF TRUTH (COLUMNS)
            // ======================================================
            var columns = new (string Header, Func<ExcelAssetInventoryDto, object> Value)[]
            {
                ("IT Asset Code", x => x.DepartmentAssetCode),
                ("Serial Number", x => x.SerialNumber),
                ("Asset Status", x => x.AssetStatus),
                ("Asset Condition", x => x.AssetCondition),
                ("Asset", x => x.Asset),
                ("Branch", x => x.Branch),
                ("Location", x => x.Location),
                ("Department", x => x.Department),
                ("Workday ID", x => x.WorkdayId),
                ("Employee Code", x => x.EmployeeCode),
                ("Current Assigned User", x => x.LastAssignedUser),
                ("Email", x => x.Email),
                ("HR Position", x => x.HrPosition),
                ("Contact Number", x => x.ContactNumber),
                ("Allocated Date", x => x.AllocatedDate?.ToString("dd-MM-yyyy") ?? "N/A"),
                ("Previously Used By", x => x.PreviouslyUser),
                ("Brand", x => x.Brand),
                ("Model", x => x.Model),
                ("Purchase Date", x => x.PurchaseDate?.ToString("dd-MM-yyyy") ?? "N/A"),
                ("End Of Life Date", x => x.EndOfLifeDate?.ToString("dd-MM-yyyy") ?? "N/A"),
                ("End Of Life Status", x => x.EndOfLifeStatus),
                ("Original Value", x => x.OriginalValue),
                ("Warranty", x => x.Warranty),
                ("Remark", x => x.Remark),
                ("Is Active", x => x.IsActive == true ? "Active" : "Inactive"),
                ("SAP Code", x => x.SAPCode),
                ("Admin Asset Code", x => x.AdminAssetCode),
                ("OAS Code", x => x.OASCode),
                ("Created Date", x => x.CreatedDate?.ToString("dd-MM-yyyy") ?? "N/A"),
                ("Useful Life (Years)", x => x.UsefulLifeYears),
                ("Depreciable Amount (₹)", x => x.DepreciableAmount),
                ("Scrap Value (₹)", x => x.ScrapValue),
                ("Current Date", x => x.CurrentDate?.ToString("dd-MM-yyyy") ?? "N/A"),
                ("Used Life (Days)", x => x.UsedLifeDays),
                ("Total Useful Life (Days)", x => x.TotalUsefulLifeDays),
                ("Per Day Depreciation (₹)", x => x.PerDayDepreciation),
                ("Total Depreciation (₹)", x => x.TotalDepreciation),
                ("Written Down Value (₹)", x => x.WrittenDownValue),
                ("Max(WDV, Scrap)", x => x.MaxWrittenDownOrScrapValue)
            };

            // ======================================================
            // ✅ WRITE HEADERS
            // ======================================================
            for (int col = 0; col < columns.Length; col++)
            {
                var cell = worksheet.Cells[1, col + 1];
                cell.Value = columns[col].Header;
                cell.Style.Font.Bold = true;
                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Gray);
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            // ======================================================
            // ✅ WRITE DATA
            // ======================================================
            int row = 2;
            foreach (var item in viewAssetInventories)
            {
                for (int col = 0; col < columns.Length; col++)
                {
                    worksheet.Cells[row, col + 1].Value =
                        columns[col].Value(item);
                }
                row++;
            }

            // ======================================================
            // ✅ AUTO FIT
            // ======================================================
            if (worksheet.Dimension != null)
            {
                worksheet.Cells[worksheet.Dimension.Address]
                         .AutoFitColumns();
            }

            // ======================================================
            // ✅ ADD TABLE
            // ======================================================
            string lastColumn =
                ExcelCellAddress.GetColumnLetter(columns.Length);

            string tableRange =
                $"A1:{lastColumn}{viewAssetInventories.Count + 1}";

            var table = worksheet.Tables.Add(
                worksheet.Cells[tableRange],
                "AssetInventoryTable");

            table.TableStyle =
                OfficeOpenXml.Table.TableStyles.Light8;

            table.ShowFilter = true;

            return package.GetAsByteArray();
        }

        #endregion

        #region Export - Logistics Assets
        public async Task<byte[]> ExportLogisticsAssetInventoryAsync(AssetInventoryParams inventoryParams)
        {
            var user = await _utilityService.GetUserByIdAsync(
                _identityContext.UserId.ToString());

            var query = BuildFilteredAssetInventoryQuery(inventoryParams, user)
                            .OrderByDescending(r => r.Id);

            var assets = await query.ToListAsync();

            var viewAssetInventories =
                _mapper.Map<List<ExcelAssetInventoryLogisticDto>>(assets);

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Asset Inventory");

            // ======================================================
            // ✅ SINGLE SOURCE OF TRUTH FOR COLUMNS
            // ======================================================
            var columns = new (string Header, Func<ExcelAssetInventoryLogisticDto, object?> Value)[]
            {
                ("Warehouse", x => x.Warehouse),
                ("WH Space", x => x.FixSpace),
                ("Ownership", x => x.OwnershipCode),
                ("Acquisition Type", x => x.AcquisitionType),
                ("Asset", x => x.Asset),
                ("SAP Code", x => x.SAPCode),
                ("Admin Asset Code", x => x.AdminAssetCode),
                ("Brand", x => x.Brand),
                ("Model", x => x.Model),
                ("Serial Number", x => x.SerialNumber),
                ("Quantity", x => x.Quantity),
                ("Purchase Date", x => x.PurchaseDate?.ToString("dd-MM-yyyy") ?? "N/A"),
                ("End Of Life Date", x => x.EndOfLifeDate?.ToString("dd-MM-yyyy") ?? "N/A"),
                ("End Of Life Status", x => x.EndOfLifeStatus),
                ("Original Value", x => x.OriginalValue),
                ("Warranty", x => x.Warranty),
                ("Branch", x => x.Branch),
                ("Location", x => x.Location),
                ("Department", x => x.Department),
                ("Remark", x => x.Remark)
            };

            // ======================================================
            // ✅ WRITE HEADERS
            // ======================================================
            for (int col = 0; col < columns.Length; col++)
            {
                var cell = worksheet.Cells[1, col + 1];
                cell.Value = columns[col].Header;
                cell.Style.Font.Bold = true;
                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Gray);
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            // ======================================================
            // ✅ WRITE ROW DATA
            // ======================================================
            int row = 2;
            foreach (var item in viewAssetInventories)
            {
                for (int col = 0; col < columns.Length; col++)
                {
                    worksheet.Cells[row, col + 1].Value =
                        columns[col].Value(item);
                }
                row++;
            }

            // ======================================================
            // ✅ AUTO-FIT COLUMNS
            // ======================================================
            if (worksheet.Dimension != null)
            {
                worksheet.Cells[worksheet.Dimension.Address]
                         .AutoFitColumns();
            }

            // ======================================================
            // ✅ ADD EXCEL TABLE
            // ======================================================
            string lastColumnLetter =
                ExcelCellAddress.GetColumnLetter(columns.Length);

            string tableRange =
                $"A1:{lastColumnLetter}{viewAssetInventories.Count + 1}";

            var table =
                worksheet.Tables.Add(
                    worksheet.Cells[tableRange],
                    "AssetInventoryTable");

            table.TableStyle =
                OfficeOpenXml.Table.TableStyles.Light8;

            table.ShowFilter = true;

            return package.GetAsByteArray();
        }

        //public async Task<byte[]> ExportLogisticsAssetInventoryAsync(AssetInventoryParams inventoryParams)
        //{
        //    var user = await _utilityService.GetUserByIdAsync(_identityContext.UserId.ToString());
        //    var query = BuildFilteredAssetInventoryQuery(inventoryParams, user).OrderByDescending(r => r.Id);
        //    var assets = await query.ToListAsync();
        //    var asOfDate = DateOnly.FromDateTime(DateTime.UtcNow);
        //    var viewAssetInventories = _mapper.Map<List<ExcelAssetInventoryLogisticDto>>(assets);
        //    using var package = new ExcelPackage();
        //    var worksheet = package.Workbook.Worksheets.Add("Asset Inventory");

        //    // ✅ Final column headers (39 total)
        //    string[] headers = ["Warehouse", "WH Space", "Ownership",  "AcquisitionType", "Asset","SAP Code", "Admin Asset Code", "Brand", "Model",
        //        "Serial Number", "Quantity","Purchase Date","End Of Life Date","End Of Life Status", "Original Value", "Warranty", "Branch", "Location", "Department", "Remark"];

        //    // ✅ Write headers
        //    for (int i = 0; i < headers.Length; i++)
        //    {

        //        worksheet.Cells[1, i + 1].Value = headers[i];
        //        worksheet.Cells[1, i + 1].Style.Font.Bold = true;
        //        worksheet.Cells[1, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
        //        worksheet.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Gray);
        //        worksheet.Cells[1, i + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        //    }


        //    int row = 2;
        //    foreach (var item in viewAssetInventories)
        //    {
        //        worksheet.Cells[row, 1].Value = item.Warehouse;
        //        worksheet.Cells[row, 2].Value = item.FixSpace;
        //        worksheet.Cells[row, 3].Value = item.OwnershipCode;
        //        worksheet.Cells[row, 4].Value = item.AcquisitionType;
        //        worksheet.Cells[row, 5].Value = item.Asset;
        //        worksheet.Cells[row, 6].Value = item.SAPCode;
        //        worksheet.Cells[row, 7].Value = item.AdminAssetCode;
        //        worksheet.Cells[row, 8].Value = item.Brand;
        //        worksheet.Cells[row, 9].Value = item.Model;
        //        worksheet.Cells[row, 10].Value = item.SerialNumber;
        //        worksheet.Cells[row, 10].Value = item.Quantity;
        //        worksheet.Cells[row, 11].Value = item.PurchaseDate?.ToString("dd-MM-yyyy") ?? "N/A";
        //        worksheet.Cells[row, 12].Value = item.EndOfLifeDate?.ToString("dd-MM-yyyy") ?? "N/A";
        //        worksheet.Cells[row, 13].Value = item.EndOfLifeStatus;
        //        worksheet.Cells[row, 14].Value = item.OriginalValue;
        //        worksheet.Cells[row, 15].Value = item.Warranty.ToString();
        //        worksheet.Cells[row, 16].Value = item.Branch;        // ✅ moved to correct column
        //        worksheet.Cells[row, 17].Value = item.Location;
        //        worksheet.Cells[row, 18].Value = item.Department;
        //        worksheet.Cells[row, 19].Value = item.Remark;
        //        row++;
        //    }

        //    // Auto-fit columns
        //    if (worksheet.Dimension != null)
        //    {
        //        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
        //    }

        //    // Format date columns
        //    if (viewAssetInventories.Any())
        //    {
        //        int totalRows = viewAssetInventories.Count + 1;
        //        worksheet.Cells[$"O2:O{totalRows}"].Style.Numberformat.Format = "dd-MM-yyyy"; // Allocated Date
        //    }

        //    // Add table
        //    string lastColumnLetter = worksheet.Cells[1, headers.Length].Address[..^1];
        //    string tableRange = $"A1:{lastColumnLetter}{viewAssetInventories.Count + 1}";
        //    var table = worksheet.Tables.Add(worksheet.Cells[tableRange], "AssetInventoryTable");
        //    table.TableStyle = OfficeOpenXml.Table.TableStyles.Light8;
        //    table.ShowFilter = true;

        //    return package.GetAsByteArray();
        //}
        #endregion

    }
}
