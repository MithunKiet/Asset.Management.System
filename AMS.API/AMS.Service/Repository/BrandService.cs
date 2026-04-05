using AMS.DataAccess.Data;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using AMS.Service.IRepository;
using Dapper;
using DocumentFormat.OpenXml.InkML;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using OfficeOpenXml.Table;
using System.Data;
using static Org.BouncyCastle.Asn1.Cmp.Challenge;

namespace AMS.Service.Repository
{
    public class BrandService(ApplicationDbContext context, IConfiguration config) : IBrandService
    {
        private readonly IConfiguration _config = config;
        private readonly ApplicationDbContext _context = context;
        public async Task<Response<BrandMasterDto>> CreateBrandAsync(BrandMasterDto brand, string userId)
        {
            int status = 0; string message = string.Empty;
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", brand.Id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
            queryParameters.Add("@Name", brand.Name);
            queryParameters.Add("@Code", brand.Code);
            queryParameters.Add("@CreatedBy", userId);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(sql: "SP_ManageBrand", param: queryParameters, commandType: CommandType.StoredProcedure);
                status = queryParameters.Get<int>("Status");
                message = queryParameters.Get<string>("Message");
                brand.Id = queryParameters.Get<int>("Id");
            }
            return new Response<BrandMasterDto>(brand, status == 1, message: message);

        }

        public async Task<Response<List<BrandDto>>> GetBrandsAsync()
        {
            // Query the database for non-deleted brand
            var brands = await _context.BrandMasters
                .Where(r => !r.IsDeleted)
                .Select(r => new BrandDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Code = r.Code,
                    IsActive = r.IsActive,
                    DisplayOrder = r.DisplayOrder,
                    CreatedDate = r.CreatedDate
                }).OrderBy(o => o.Name).ToListAsync();
            var message = brands.Count != 0 ? $"Number of brand(s) found: {brands.Count}" : "No brand found.";
            return new Response<List<BrandDto>>(brands, brands.Count != 0, message: message);

        }

        public async Task<Response<List<BrandDto>>> GetActiveBrandsAsync()
        {
            // Query the database for non-deleted brand
            var brands = await _context.BrandMasters
                .Where(r => !r.IsDeleted && r.IsActive == true)
                .Select(r => new BrandDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Code = r.Code,
                    IsActive = r.IsActive,
                    DisplayOrder = r.DisplayOrder,
                    CreatedDate = r.CreatedDate
                }).OrderBy(o=>o.Name).ToListAsync();
            var message = brands.Count != 0 ? $"Number of brand(s) found: {brands.Count}" : "No brand found.";
            return new Response<List<BrandDto>>(brands, brands.Count != 0, message: message);

        }

        public async Task<Response<List<AssetBrandDto>>> GetBrandsByAssetAsync(int assetId)
        {
            var query = await _context.AssetBrandMapping
                       .Where(abm => abm.AssetId == assetId)
                       .Join(_context.AssetMasters.Where(r => !r.IsDeleted && r.IsActive == true),
                             abm => abm.AssetId,
                             am => am.Id,
                             (abm, am) => new { abm, am })  // Intermediate projection to avoid multiple joins in one step
                       .Join(_context.BrandMasters.Where(r => !r.IsDeleted && r.IsActive == true),
                             temp => temp.abm.BrandId,
                             bm => bm.Id,
                             (temp, bm) => new AssetBrandDto
                             {
                                 AssetId = temp.abm.AssetId,
                                 AssetCode = temp.am.Code,
                                 AssetName = temp.am.Name,
                                 BrandId = temp.abm.BrandId,
                                 BrandCode = bm.Code,
                                 BrandName = bm.Name
                             })
                       .OrderBy(x => x.BrandName) 
                       .ToListAsync();
            // 2. Generate a meaningful message based on the result
            var found = query.Count != 0;
            var message = found
                ? $"Number of brand(s) found: {query.Count}"
                : "No brand found.";

            // 3. Return the result wrapped in your generic Response type
            return new Response<List<AssetBrandDto>>(query, found, message);
        }

        public async Task<PagedList<BrandDto>> RetrievePaginatedBrandsAsync(BrandParams brandParams)
        {
            // Validate and normalize pagination parameters
            brandParams.PageIndex = brandParams.PageIndex > 0 ? brandParams.PageIndex : 1;
            brandParams.PageSize = brandParams.PageSize > 0 ? brandParams.PageSize : 10;

            // Construct the base query with filters applied directly
            var query = _context.BrandMasters
                .Where(r => !r.IsDeleted &&
                    (string.IsNullOrWhiteSpace(brandParams.Name) || r.Name.Contains(brandParams.Name)) &&
                    (string.IsNullOrWhiteSpace(brandParams.Code) || r.Code.Contains(brandParams.Code)));

            // Apply sorting based on the Sort parameter, with a default fallback
            query = brandParams.Sort?.ToLower() switch
            {
                "name" => query.OrderBy(r => r.Name),
                "code" => query.OrderBy(r => r.Code),
                "createddate" => query.OrderBy(r => r.CreatedDate),
                _ => query.OrderBy(r => r.DisplayOrder) // Default sort
            };

            // Project directly to BrandDto to minimize data transfer
            var brandDtoQuery = query.Select(r => new BrandDto
            {
                Id = r.Id,
                Name = r.Name,
                Code = r.Code,
                IsActive = r.IsActive,
                DisplayOrder = r.DisplayOrder,
                CreatedDate = r.CreatedDate
            });

            // Use the PagedList.CreateAsync method for pagination
            return await PagedList<BrandDto>.CreateAsync(
                brandDtoQuery,
                brandParams.PageIndex,
                brandParams.PageSize
            );
        }
 
        public async Task<byte[]> ExcelExportAsync()
        {
            // Fetch brand data from the database
            var brands = await _context.BrandMasters
                .Where(r => !r.IsDeleted)
                .Select(r => new BrandDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Code = r.Code,
                    IsActive = r.IsActive,
                    DisplayOrder = r.DisplayOrder,
                    CreatedDate = r.CreatedDate
                }).ToListAsync();

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Brands");

            // Define headers
            var headers = new[] { "Code", "Name", "Is Active", "Created Date" };

            // Add headers with formatting
            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cells[1, i + 1].Value = headers[i];
                worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                worksheet.Cells[1, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                worksheet.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.Gray);
                worksheet.Cells[1, i + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            // Add data rows using LoadFromCollection for better performance
            worksheet.Cells["A2"].LoadFromCollection(brands.Select(b => new
            {
                b.Code,
                b.Name,
                IsActive = b.IsActive ? "Yes" : "No",
                b.CreatedDate // No need to convert to string; format applied separately
            }), false);

            // Get the last row index
            int totalRows = brands.Count + 1;

            // Format the Created Date column properly
            worksheet.Cells[$"D2:D{totalRows}"].Style.Numberformat.Format = "dd-MM-yyyy";

            // Apply a table style
            var tableRange = $"A1:D{totalRows}";
            var table = worksheet.Tables.Add(worksheet.Cells[tableRange], "BrandsTable");
            table.TableStyle = TableStyles.Medium6; // Medium Blue Table Style
            table.ShowFilter = true; // Enable filtering

            // Auto-fit columns safely
            if (worksheet.Dimension != null)
            {
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            }

            // Return the Excel file as a byte array
            return package.GetAsByteArray();
        }

        public async Task<Response<BrandDto>> UpdateBrandStatusAsync(int id, int userId)
        {
            var brandDb = await _context.BrandMasters.Where(r => r.Id == id && !r.IsDeleted).FirstOrDefaultAsync();
            if (brandDb == null)
            {
                return new Response<BrandDto>(null, false, message: "No brand found.");
            }
            brandDb.IsActive = !brandDb.IsActive;
            brandDb.UpdatedBy = userId;
            brandDb.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var regionDto = new BrandDto
            {
                Id = brandDb.Id,
                Name = brandDb.Name,
                IsActive = brandDb.IsActive,

            };
            return new Response<BrandDto>(regionDto, true, message: "brand status updated successfully.");
        }

        public async Task<Response<BrandDto>> DeleteBrandAsync(int id, int userId)
        {
            var brandDb = await _context.BrandMasters.Where(r => r.Id == id).FirstOrDefaultAsync();
            if (brandDb == null)
            {
                return new Response<BrandDto>(null, false, message: "No brand found.");
            }
            brandDb.IsActive = false;
            brandDb.IsDeleted = true;
            brandDb.DeletedBy = userId;
            brandDb.DeletedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new Response<BrandDto>(null, true, message: "brand deleted successfully.");
        }

    }
}
