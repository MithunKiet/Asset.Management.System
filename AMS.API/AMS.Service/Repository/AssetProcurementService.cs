using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.Asset;
using AMS.Model.Dto.Request.AssetProcurement;
using AMS.Model.Dto.ViewDto.Asset;
using AMS.Model.Entities.Views.Asset;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using AMS.Service.Helper;
using AMS.Service.IRepository;
using AutoMapper;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Data;

namespace AMS.Service.Repository
{
    public class AssetProcurementService(ApplicationDbContext db, IdentityContextDto identityContext, IConfiguration config, IMapper mapper) : IAssetProcurementService
    {
        private readonly ApplicationDbContext _db = db;
        private readonly IdentityContextDto _identityContext = identityContext;
        private readonly IConfiguration _config = config;
        private readonly IMapper _mapper = mapper;

        #region private
        private IQueryable<AssetProcurementDetailView> BuildFilteredAssetProcurementQuery(AssetProcurementParam p)
        {
            var query = _db.V_AssetProcurementDetails
                .Where(r => !r.IsDeleted);

            query = QueryFilterHelper.ApplyTextFilter(query, r => r.RequirementCode, p.RequirementCode);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.FinancialYear, p.FinancialYear);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Asset, p.Asset);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Department, p.Department);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Organization, p.Organization);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.Remarks, p.Remarks);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.KeyNumber, p.KeyNumber);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.UnitRate.ToString(), p.UnitRate.ToString());
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.OASCode, p.OASCode);
            query = QueryFilterHelper.ApplyTextFilter(query, r => r.PurchaseOrderNumber, p.PurchaseOrderNumber);

            query = query.Where(r =>
                r.OrganizationId == _identityContext.OrganizationId);


            return query;
        }
        private static DataTable ToAssetProcurementDetailTable(List<AssetProcurementDetailTVPDto> details)
        {
            var table = new DataTable();
            table.Columns.Add("AssetMasterId", typeof(int));
            table.Columns.Add("DepartmentId", typeof(int));
            table.Columns.Add("Remarks", typeof(string));
            table.Columns.Add("UnitRate", typeof(decimal));
            table.Columns.Add("PlannedQty", typeof(int));
            table.Columns.Add("KeyNumber", typeof(string));

            foreach (var d in details)
            {
                table.Rows.Add(
                    0,
                    d.DepartmentId,
                    d.Remarks,
                    d.UnitRate,
                    d.PlannedQty,
                    d.KeyNumber
                );
            }

            return table;
        }
        private async Task<Response<int>> CreateAssetProcurementAsync(AssetProcurementRequestDto request)
        {
            using var connection = new SqlConnection(
                _config.GetConnectionString("DefaultConnection")
            );

            var parameters = new DynamicParameters();

            parameters.Add("@OrganizationId", _identityContext.OrganizationId);
            parameters.Add("@FinancialYear", request.FinancialYear);
            parameters.Add("@AssetMasterId", request.AssetMasterId);
            parameters.Add("@OASCode", request.OASCode?.Trim());
            parameters.Add("@PurchaseOrderNumber", request.PurchaseOrder?.Trim());
            parameters.Add("@CreatedBy", _identityContext.UserId);

            parameters.Add(
                "@Details",
                ToAssetProcurementDetailTable(request.Details),
                dbType: DbType.Object,
                direction: ParameterDirection.Input
            );

            parameters.Add("@RequirementId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            parameters.Add("@RequirementCode", dbType: DbType.String, size: 50, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);
            parameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "SP_AssetProcurementCreate",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            int status = parameters.Get<int>("@Status");
            string message = parameters.Get<string>("@Message");
            int requirementId = parameters.Get<int>("@RequirementId");

            return new Response<int>
            {
                Data = requirementId,
                IsSucceeded = status == 1,
                Message = message
            };
        }
        private async Task<Response<int>> UpdateAssetProcurementAsync(AssetProcurementRequestDto request)
        {
            using var connection = new SqlConnection(
                _config.GetConnectionString("DefaultConnection"));

            var parameters = new DynamicParameters();

            parameters.Add("@HeaderId", request.HeaderId);
            parameters.Add("@OrganizationId", _identityContext.OrganizationId);
            parameters.Add("@FinancialYear", request.FinancialYear);
            parameters.Add("@AssetMasterId", request.AssetMasterId);
            parameters.Add("@OASCode", request.OASCode?.Trim());
            parameters.Add("@PurchaseOrderNumber", request.PurchaseOrder?.Trim());
            parameters.Add("@UpdatedBy", _identityContext.UserId);

            parameters.Add("@Details",
                ToAssetProcurementDetailTable(request.Details),
                DbType.Object);

            parameters.Add("@Message", dbType: DbType.String, size: 500,
                direction: ParameterDirection.Output);
            parameters.Add("@Status", dbType: DbType.Int32,
                direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "SP_AssetProcurementUpdate",
                parameters,
                commandType: CommandType.StoredProcedure);

            int status = parameters.Get<int>("@Status");
            string message = parameters.Get<string>("@Message");

            return new Response<int>
            {
                Data = request.HeaderId,
                IsSucceeded = status == 1,
                Message = message
            };
        }
        #endregion

        #region public
        public async Task<Response<int>> SaveAssetProcurementAsync(AssetProcurementRequestDto request)
        {
            if (request.HeaderId == 0)
            {
                return await CreateAssetProcurementAsync(request);
            }
            else
            {
                return await UpdateAssetProcurementAsync(request);

            }
        }

         

        public async Task<PagedList<AssetProcurementDetailViewDto>> RetrievePaginatedAssetProcurementAsync(AssetProcurementParam param)
        {
            // Ensure valid pagination parameters
            param.PageIndex = Math.Max(param.PageIndex, 1);
            param.PageSize = Math.Max(param.PageSize, 10);

            int pageIndex = param.PageIndex;
            int pageSize = param.PageSize;

            // 🔹 Build base query (Requirement-based, NOT inventory)
            var query = BuildFilteredAssetProcurementQuery(param);

            // 🔹 Apply sorting dynamically
            query = QueryFilterHelper.ApplySorting(query, param.Sort);

            // 🔹 Debug SQL (optional)
            var sqlQuery = query.ToQueryString();
            Console.WriteLine(sqlQuery);

            // 🔹 Total count (before paging)
            int totalCount = await query.CountAsync();

            // 🔹 Map View → DTO
            var requirementQuery =
                _mapper.ProjectTo<AssetProcurementDetailViewDto>(query);

            // 🔹 Return paginated result

            return new PagedList<AssetProcurementDetailViewDto>(
                requirementQuery,
                totalCount,
                pageIndex,
                pageSize
            );
        }

        public async Task<Response<AssetProcurementAggregateDto>> GetAssetProcurementByIdAsync(int id)
        {
            using var connection = new SqlConnection(
                _config.GetConnectionString("DefaultConnection")
            );

            var parameters = new DynamicParameters();
            parameters.Add("@Id", id, DbType.Int32);

            using var multi = await connection.QueryMultipleAsync(
                "SP_AssetProcurementGetHeaderAndDetailsById",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            var header = await multi.ReadFirstOrDefaultAsync<AssetProcurementHeaderDto>();
            var details = (await multi.ReadAsync<AssetProcurementDetailDto>()).ToList();

            if (header == null)
            {
                return new Response<AssetProcurementAggregateDto>
                {
                    Data = null,
                    IsSucceeded = false,
                    Message = "Asset Requirement not found"
                };
            }

            var aggregate = new AssetProcurementAggregateDto
            {
                Header = header,
                Details = details
            };

            return new Response<AssetProcurementAggregateDto>
            {
                Data = aggregate,
                IsSucceeded = true,
                Message = "Asset Requirement fetched successfully"
            };
        }

         
        public async Task<Response<bool>> CloseFinancialYearAsync(string fromFinancialYear)
        {
            using var connection = new SqlConnection(
                _config.GetConnectionString("DefaultConnection")
            );

            // 1️⃣ Derive FY values
            string toFinancialYear = FinancialYearHelper.GetNextFinancialYear(fromFinancialYear);
            DateTime yearEndDate = FinancialYearHelper.GetFinancialYearEndDate(fromFinancialYear);

            var parameters = new DynamicParameters();
            parameters.Add("@OrganizationId", _identityContext.OrganizationId);
            parameters.Add("@FromFinancialYear", fromFinancialYear);
            parameters.Add("@ToFinancialYear", toFinancialYear);
            parameters.Add("@YearEndDate", yearEndDate);
            parameters.Add("@UserId", _identityContext.UserId);

            parameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);
            parameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await connection.ExecuteAsync(
                "SP_CloseFinancialYear",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            int status = parameters.Get<int>("@Status");
            string message = parameters.Get<string>("@Message");

            return new Response<bool>
            {
                Data = status == 1,
                IsSucceeded = status == 1,
                Message = message
            };
        }

        public async Task<byte[]> ExcelExportAsync(AssetProcurementParam @params)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            var query = BuildFilteredAssetProcurementQuery(@params)
                            .OrderByDescending(r => r.Id);

            var assetsRequirment = await query.ToListAsync();

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Asset Requirement");

            // HEADERS
            string[] headers =
            ["Requirement Code", "Request Date", "Year", "Asset",
             "Department", "Remarks", "Unit Rate", "Planned Qty", "Amount",
             "Alloc. Qty", "Bal. Qty", "Key Number", "OAS Code", "Purchase Order Number"];

            // Header Row
            for (int i = 0; i < headers.Length; i++)
            {


                var cell = worksheet.Cells[1, i + 1];
                cell[1, i + 1].Value = headers[i];
                cell[1, i + 1].Style.Font.Bold = true;
                cell[1, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                cell[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Gray);
                cell[1, i + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            // Data Rows
            int row = 2;
            foreach (var item in assetsRequirment)
            {
                worksheet.Cells[row, 1].Value = item.RequirementCode;
                worksheet.Cells[row, 2].Value = item.RequestDate;
                worksheet.Cells[row, 3].Value = item.FinancialYear;
                worksheet.Cells[row, 4].Value = item.Asset;
                worksheet.Cells[row, 5].Value = item.Department;
                worksheet.Cells[row, 6].Value = item.Remarks;
                worksheet.Cells[row, 7].Value = item.UnitRate;
                worksheet.Cells[row, 8].Value = item.PlannedQty;
                worksheet.Cells[row, 9].Value = item.Amount;
                worksheet.Cells[row, 10].Value = item.AllocatedQty;
                worksheet.Cells[row, 11].Value = item.BalanceQty;
                worksheet.Cells[row, 12].Value = item.KeyNumber;
                worksheet.Cells[row, 13].Value = item.OASCode;
                worksheet.Cells[row, 14].Value = item.PurchaseOrderNumber;
                row++;
            }

            // Date Format (Request Date → Column B)
            if (assetsRequirment.Count != 0)
            {
                worksheet.Cells[$"B2:B{assetsRequirment.Count + 1}"]
                         .Style.Numberformat.Format = "dd-MM-yyyy";
            }

            // Auto Fit
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // Table Format (Safe column range)
            var tableRange = worksheet.Cells[1, 1, assetsRequirment.Count + 1, headers.Length];
            var table = worksheet.Tables.Add(tableRange, "AssetRequirementReport");
            table.TableStyle = OfficeOpenXml.Table.TableStyles.Light8;
            table.ShowFilter = true;

            return package.GetAsByteArray();
        }
        #endregion
    }
}
