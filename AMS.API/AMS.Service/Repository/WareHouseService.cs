using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.Exports;
using AMS.Model.Dto.Logistics;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.Request;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Entities.Views.Logistics;
using AMS.Model.Entities.Views.Logistics.TransferAsset;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Pagging.Logistics;
using AMS.Model.Response;
using AMS.Service.Helper;
using AMS.Service.IRepository;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dapper;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Data;
using System.Drawing;
using System.Reflection;

namespace AMS.Service.Repository
{
    public class WareHouseService(ApplicationDbContext context, IMapper mapper, IConfiguration config,
        UtilityService utilityService, IdentityContextDto identityContext) : IWareHouseService
    {
        private readonly ApplicationDbContext _context = context;
        private readonly IMapper _mapper = mapper;
        private readonly IConfiguration _config = config;
        private readonly UtilityService _utilityService = utilityService;
        private readonly IdentityContextDto _identityContext = identityContext;


        #region ManageWarehouse
        public async Task<Response<WareHouseRequestDto>> ManageWarehouseAsync(WareHouseRequestDto @params)
        {
            int status = 0; string message = string.Empty;

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", @params.Id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
            queryParameters.Add("@Code", @params.Code);
            queryParameters.Add("@Name", @params.Name);
            queryParameters.Add("@PlantCode", @params.PlantCode);
            queryParameters.Add("@FixSpace", @params.FixSpace);
            queryParameters.Add("@RegionId", @params.RegionId);
            queryParameters.Add("@Class", @params.Class);
            queryParameters.Add("@CreatedBy", _identityContext.UserId);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(sql: "SP_ManageWarehouse", param: queryParameters, commandType: CommandType.StoredProcedure);
                status = queryParameters.Get<int>("Status");
                message = queryParameters.Get<string>("Message");
                @params.Id = queryParameters.Get<int>("Id");
            }
            return new Response<WareHouseRequestDto>(@params, status == 1, message: message);
        }
        #endregion

        #region GetAllWarehousesAsync
        public async Task<Response<object>> GetAllWarehousesAsync()
        {
            var warehouses = await _context.V_WareHouseMasters
                .AsNoTracking()
                .Where(x => !x.IsDeleted)
                 .Select(x => new
                 {
                     x.Id,
                     x.Name,
                     x.PlantCode,
                     x.FixSpace,
                     x.Class
                     // Add other mapped fields as needed
                 }).OrderBy(a => a.Name)
                .ToListAsync();

            return new Response<object>(warehouses, true, "All warehouses retrieved successfully.");
        }
        #endregion

        #region GetActiveWarehousesAsync
        public async Task<Response<object>> GetActiveWarehousesAsync()
        {
            var warehouses = await _context.V_WareHouseMasters
                .AsNoTracking()
                .Where(x => !x.IsDeleted && x.IsActive)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.PlantCode,
                    x.FixSpace,
                    x.Class
                    // Add other mapped fields as needed
                }).OrderBy(a=>a.Name)
                .ToListAsync();

            return new Response<object>(warehouses, true, "Active warehouses retrieved successfully.");
        }
        #endregion

        #region GetActiveWarehousesByRegionId
        public async Task<Response<object>> GetActiveWarehousesByRegionIdAsync(int regionId)
        {
            var warehouses = await _context.V_WareHouseMasters
                .AsNoTracking()
                .Where(x => x.IsActive && !x.IsDeleted && x.RegionId == regionId)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.FixSpace,
                    x.PlantCode,
                    x.Region,
                    x.Class
                }).OrderBy(a => a.Name)
                .ToListAsync();

            return new Response<object>(warehouses, true, "Active warehouses retrieved successfully.");
        }
        #endregion


        #region Pagging
        public async Task<PagedList<ViewWareHouseDto>> RetrievePaginatedWarehouseAsync(WarehouseParam @params, string userId)
        {
            var user = await _utilityService.GetUserByIdAsync(userId);

            // Ensure valid pagination parameters
            @params.PageIndex = Math.Max(@params.PageIndex, 1);
            @params.PageSize = Math.Max(@params.PageSize, 50);

            var baseQuery = BuildWarehouseQuery(@params);

            var sortedQuery = ApplySorting(baseQuery, @params.Sort);

            return await PagedList<ViewWareHouseDto>.CreateAsync(sortedQuery, @params.PageIndex, @params.PageSize);
        }
        private IQueryable<ViewWareHouseDto> BuildWarehouseQuery(WarehouseParam @params)
        {
            var query = _context.V_WareHouseMasters
                .AsNoTracking()
                .Where(x => !x.IsDeleted);

            if (!string.IsNullOrWhiteSpace(@params.Code))
                query = query.Where(x => x.Code.Contains(@params.Code));

            if (!string.IsNullOrWhiteSpace(@params.Name))
                query = query.Where(x => x.Name.Contains(@params.Name));

            if (!string.IsNullOrWhiteSpace(@params.PlantCode))
                query = query.Where(x => x.PlantCode.Contains(@params.PlantCode));

            if (@params.FixSpace > 0)
                query = query.Where(x => x.FixSpace == @params.FixSpace);

            if (!string.IsNullOrWhiteSpace(@params.Region))
                query = query.Where(x => x.Region.Contains(@params.Region));
            return query.ProjectTo<ViewWareHouseDto>(_mapper.ConfigurationProvider);


        }
        private static IQueryable<ViewWareHouseDto> ApplySorting(IQueryable<ViewWareHouseDto> query, string sort)
        {
            if (string.IsNullOrWhiteSpace(sort))
                return query.OrderByDescending(x => x.Id); // Default fallback

            var isDescending = sort.EndsWith(" desc", StringComparison.OrdinalIgnoreCase);
            var sortField = sort.Split(' ')[0];

            var property = typeof(ViewWareHouseDto).GetProperty(sortField, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

            if (property == null)
                return query.OrderByDescending(x => x.Id); // Safe fallback again

            return isDescending
                ? query.OrderByDescending(x => EF.Property<object>(x, property.Name))
                : query.OrderBy(x => EF.Property<object>(x, property.Name));
        }
        #endregion

        #region UpdateWarehouseStatus
        public async Task<Response<dynamic>> UpdateWarehouseStatusAsync(int id)
        {
            var warehouse = await _context.WareHouseMasters.FindAsync(id);

            if (warehouse == null || warehouse.IsDeleted)
            {
                return new Response<dynamic>(null, false, "No warehouse record found.");
            }

            warehouse.IsActive = !warehouse.IsActive;
            warehouse.UpdatedBy = _identityContext.UserId;
            warehouse.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var dto = _mapper.Map<dynamic>(warehouse);

            return new Response<dynamic>(dto, true, "Warehouse status updated successfully.");
        }
        #endregion

        #region DeleteWarehouse
        public async Task<Response<dynamic>> DeleteWarehouseAsync(int id)
        {
            var warehouse = await _context.WareHouseMasters.FirstOrDefaultAsync(w => w.Id == id);

            if (warehouse == null)
            {
                return new Response<dynamic>(null, false, "No warehouse record found.");
            }

            warehouse.IsActive = false;
            warehouse.IsDeleted = true;
            warehouse.DeletedBy = _identityContext.UserId;
            warehouse.DeletedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new Response<dynamic>(null, true, "Warehouse deleted successfully.");
        }
        #endregion

        #region
        public async Task<byte[]> ExcelExportAsync(WarehouseParam @params)
        {
            var query = BuildWarehouseQuery(@params).OrderByDescending(r => r.Id);

            var warehouseList = await query.ToListAsync();
            var dtoList = _mapper.Map<List<ViewWareHouseDto>>(warehouseList);

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Warehouse");

            // Define headers and field extractors
            var headers = new[] { "Region", "Code", "Warehouse Name", "Plant Code", "Fix Space", "Status", "Created Date" };

            // Set header row
            for (int col = 0; col < headers.Length; col++)
            {
                var cell = worksheet.Cells[1, col + 1];
                cell.Value = headers[col];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Gray);
                cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            // Populate data rows
            for (int i = 0; i < dtoList.Count; i++)
            {
                var dto = dtoList[i];
                int row = i + 2;
                worksheet.Cells[row, 1].Value = dto.Region;
                worksheet.Cells[row, 2].Value = dto.Code;
                worksheet.Cells[row, 3].Value = dto.Name;
                worksheet.Cells[row, 4].Value = dto.PlantCode;
                worksheet.Cells[row, 5].Value = dto.FixSpace;
                worksheet.Cells[row, 6].Value = dto.IsActive ? "Active" : "Inactive";
                worksheet.Cells[row, 7].Value = dto.CreatedDate.ToString("dd-MM-yyyy hh:mm tt") ?? "N/A";
            }

            // Auto-fit columns
            if (worksheet.Dimension != null)
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Add Excel table if data exists
            if (dtoList.Count > 0)
            {
                string endColumn = worksheet.Cells[1, headers.Length].Address[..^1]; // Get last column letter
                string range = $"A1:{endColumn}{dtoList.Count + 1}";
                var table = worksheet.Tables.Add(worksheet.Cells[range], "WarehouseData");
                table.TableStyle = OfficeOpenXml.Table.TableStyles.Light8;
                table.ShowFilter = true;
            }

            return package.GetAsByteArray();
        }
        #endregion




        #region Warehouse Infrastructure

         
        public async Task<Response<WarehouseInfraRequestDto>> ManageWarehouseInfrastructureAsync(WarehouseInfraRequestDto request)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@Id", request.Id, DbType.Int64, ParameterDirection.InputOutput);
            parameters.Add("@RegionId", request.RegionId);
            parameters.Add("@WarehouseId", request.WarehouseId);
            parameters.Add("@AssetId", request.AssetId);
            parameters.Add("@Quantity", request.Quantity);
            parameters.Add("@CreatedBy", _identityContext.UserId);
            parameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 200, direction: ParameterDirection.Output);

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync();

            await connection.ExecuteAsync(
                "SP_ManageWarehouseInfrastructure",
                parameters,
                commandType: CommandType.StoredProcedure);

            int status = parameters.Get<int>("@Status");
            string message = parameters.Get<string>("@Message");
            request.Id = parameters.Get<long>("@Id");

            return new Response<WarehouseInfraRequestDto>(request, status == 1, message);
        }







        private IQueryable<WarehouseInfrastructureSummaryView> GetFilteredWarehouseInfrastructureQuery(WarehouseInfrastructureParam @params)
        {
            var query = _context.V_WarehouseInfrastructureSummaryView
                .AsNoTracking()
                .Where(x => !x.IsDeleted);

            // Apply all filters cleanly
            if (!string.IsNullOrWhiteSpace(@params.Region))
                query = query.Where(x => x.Region.Contains(@params.Region));

            if (!string.IsNullOrWhiteSpace(@params.Warehouse))
                query = query.Where(x => x.Warehouse.Contains(@params.Warehouse));

            if (!string.IsNullOrWhiteSpace(@params.WarehouseCode))
                query = query.Where(x => x.WarehouseCode.Contains(@params.WarehouseCode));

            if (!string.IsNullOrWhiteSpace(@params.WarehouseClass))
                query = query.Where(x => x.WarehouseClass.Contains(@params.WarehouseClass));

            if (!string.IsNullOrWhiteSpace(@params.AssetName))
                query = query.Where(x => x.AssetName.Contains(@params.AssetName));

            return query;
        }






        public async Task<PagedList<WarehouseInfrastructureSummaryDto>> RetrievePaginatedWarehouseInfrastructureAsync(WarehouseInfrastructureParam @params)
        {
            var query = GetFilteredWarehouseInfrastructureQuery(@params);

            // Validate Pagination

            @params.PageIndex = Math.Max(@params.PageIndex, 1);
            @params.PageSize = Math.Max(@params.PageSize, 50);

            // Apply sorting BEFORE projection
            query = QueryFilterHelper.ApplySorting(query, @params.Sort);

            // Apply AutoMapper Projection (Fastest SQL-level projection)
            var data = _mapper.ProjectTo<WarehouseInfrastructureSummaryDto>(query);

            // Return paginated list
            return await PagedList<WarehouseInfrastructureSummaryDto>.CreateAsync(data, @params.PageIndex, @params.PageSize);
        }

        public async Task<byte[]> WarehouseInfrastructureSummaryExcelExportAsync(WarehouseInfrastructureParam @params)
        {
            var user = await _utilityService.GetUserByIdAsync(_identityContext.UserId.ToString());

            var query = GetFilteredWarehouseInfrastructureQuery(@params);
            query = QueryFilterHelper.ApplySorting(query, @params.Sort);

            var data = await query.ToListAsync();

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Warehouse Infra Summary");

            // ------- HEADERS (According to UI screenshot) -------

            string[] headers =
                [
                    "Region",
                    "Warehouse",
                    "Fix Space",
                    "WH Class",
                    "Asset",
                    "Qty.",
                    "In Stock",
                    "Created Date"
                ];

            // Write headers
            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cells[1, i + 1].Value = headers[i];
                worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                worksheet.Cells[1, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                worksheet.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Silver);
                worksheet.Cells[1, i + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            // ----------- DATA FILL -----------
            int row = 2;

            foreach (var item in data)
            {
                worksheet.Cells[row, 1].Value = item.Region;
                worksheet.Cells[row, 2].Value = item.Warehouse;
                worksheet.Cells[row, 3].Value = item.FixSpace;
                worksheet.Cells[row, 4].Value = item.WarehouseClass;
                worksheet.Cells[row, 5].Value = item.AssetName;
                worksheet.Cells[row, 6].Value = item.Quantity;          // Infra Quantity
                worksheet.Cells[row, 7].Value = item.CurrentInventoryQty;        // In Stock
                worksheet.Cells[row, 8].Value = item.CreatedDate.ToString("dd-MM-yyyy");
                row++;
            }

            // Auto Fit
            if (worksheet.Dimension != null)
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Date column format
            if (data.Any())
            {
                int totalRows = data.Count + 1;
                worksheet.Cells[$"H2:H{totalRows}"].Style.Numberformat.Format = "dd-MM-yyyy";
            }

            // Add table formatting
            string lastColumn = worksheet.Cells[1, headers.Length].Address[..^1];
            string tableRange = $"A1:{lastColumn}{data.Count + 1}";
            var table = worksheet.Tables.Add(worksheet.Cells[tableRange], "WarehouseInfraTable");
            table.TableStyle = OfficeOpenXml.Table.TableStyles.Light11;
            table.ShowFilter = true;

            return package.GetAsByteArray();
        }
        #endregion

    }
}
