using AMS.DataAccess.Data;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Pagging;
using AMS.Model.Response;
using AMS.Service.IRepository;
using AutoMapper;
using Dapper;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using System.Data;
using System.Drawing;

namespace AMS.Service.Repository
{
    public class RegionService(ApplicationDbContext context, IConfiguration config) : IRegionService
    {
        private readonly IConfiguration _config = config;
        private readonly ApplicationDbContext _context = context;


        public async Task<Response<RegionMasterDto>> CreateRegionAsync(RegionMasterDto region, string userId)
        {
            int status = 0; string message = string.Empty;

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", region.Id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
            queryParameters.Add("@Name", region.Name);
            queryParameters.Add("@CreatedBy", userId);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(sql: "SP_ManageRegion", param: queryParameters, commandType: CommandType.StoredProcedure);
                status = queryParameters.Get<int>("Status");
                message = queryParameters.Get<string>("Message");
                region.Id = queryParameters.Get<int>("Id");
            }
            return new Response<RegionMasterDto>(region, status == 1, message: message);
        }

        public async Task<Response<Pagination<RegionDto>>> GetRegionAsync(PaginationParams productParams)
        {
            var regionDb = await _context.RegionMasters
                .Where(r => r.IsDeleted == false)
                .Select(r => new RegionDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Code = r.Code,
                    IsActive = r.IsActive,
                    DisplayOrder = r.DisplayOrder,
                    CreatedDate = r.CreatedDate
                })
                .ToListAsync();

            // Define a status and message (example values, adjust as necessary)
            int status = regionDb.Any() ? 1 : 0;
            string message = regionDb.Any() ? "Regions retrieved successfully." : "No regions found.";
            var regionDtoQuery = new Pagination<RegionDto>(productParams.PageIndex, productParams.PageSize, regionDb.Count, regionDb);
            return new Response<Pagination<RegionDto>>(regionDtoQuery, status == 1, message);
        }

        public async Task<Response<List<RegionDto>>> GetRegionAsync()
        {
            // Query the database for non-deleted regions
            var regions = await _context.RegionMasters
                .Where(r => !r.IsDeleted)
                .Select(r => new RegionDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Code = r.Code,
                    IsActive = r.IsActive,
                    DisplayOrder = r.DisplayOrder
                }).ToListAsync();
            var message = regions.Count != 0 ? $"Number of region(s) found: {regions.Count}" : "No regions found.";
            return new Response<List<RegionDto>>(regions, regions.Count != 0, message: message);

        }

        public async Task<Response<List<RegionDto>>> GetActiveRegionsAsync()
        {
            // Query the database for non-deleted regions
            var regions = await _context.RegionMasters
                .Where(r => !r.IsDeleted && r.IsActive == true)
                .Select(r => new RegionDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Code = r.Code,
                    IsActive = r.IsActive,
                    DisplayOrder = r.DisplayOrder
                }).ToListAsync();
            var message = regions.Count != 0 ? $"Number of region(s) found: {regions.Count}" : "No regions found.";
            return new Response<List<RegionDto>>(regions, regions.Count != 0, message: message);

        }

        public async Task<Response<RegionDto>> UpdateRegionStatusAsync(int id, int userId)
        {
            var regionDb = await _context.RegionMasters.Where(r => r.Id == id && !r.IsDeleted).FirstOrDefaultAsync();
            if (regionDb == null)
            {
                return new Response<RegionDto>(null, false, message: "No Region found.");
            }
            regionDb.IsActive = !regionDb.IsActive;
            regionDb.UpdatedBy = userId;
            regionDb.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var regionDto = new RegionDto
            {
                Id = regionDb.Id,
                Name = regionDb.Name,
                IsActive = regionDb.IsActive,

            };
            return new Response<RegionDto>(regionDto, true, message: "Region status updated successfully.");
        }

        public async Task<Response<RegionDto>> DeleteRegionAsync(int id, int userId)
        {
            var regionDb = await _context.RegionMasters.Where(r => r.Id == id).FirstOrDefaultAsync();
            if (regionDb == null)
            {
                return new Response<RegionDto>(null, false, message: "No Region found.");
            }
            regionDb.IsActive = false;
            regionDb.IsDeleted = true;
            regionDb.DeletedBy = userId;
            regionDb.DeletedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new Response<RegionDto>(null, true, message: "Region deleted successfully.");
        }

        public async Task<Response<Pagination<RegionDto>>> GetRegionPaginationAsync(PaginationParams paginationParams)
        {
            // Query the database for non-deleted regions
            var query = _context.RegionMasters
                .Where(r => !r.IsDeleted)
                .Select(r => new RegionDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Code = r.Code,
                    IsActive = r.IsActive,
                    DisplayOrder = r.DisplayOrder
                });

            // Total count for pagination
            var totalRecords = await query.CountAsync();

            // Paginate the query results
            var paginatedRegions = await query
                .Skip((paginationParams.PageIndex - 1) * paginationParams.PageSize)
                .Take(paginationParams.PageSize)
                .ToListAsync();

            // Create the paginated response
            var paginationResult = new Pagination<RegionDto>(
                paginationParams.PageIndex,
                paginationParams.PageSize,
                totalRecords,
                paginatedRegions
            );

            // Define the response status and message
            var status = paginatedRegions.Any();
            var message = status ? "Regions retrieved successfully." : "No regions found.";

            // Return the response
            return new Response<Pagination<RegionDto>>(
                paginationResult,
                status,
                message
            );
        }

        public async Task<byte[]> ExcelExportAsync()
        {
            var regions = await _context.RegionMasters
                 .Where(r => !r.IsDeleted)
                 .Select(r => new RegionDto
                 {
                     Id = r.Id,
                     Name = r.Name,
                     Code = r.Code,
                     IsActive = r.IsActive,
                     DisplayOrder = r.DisplayOrder,
                     CreatedDate = r.CreatedDate
                 }).ToListAsync();

            // Create an Excel package
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Regions");

            // Add header row
            worksheet.Cells[1, 1].Value = "Code";
            worksheet.Cells[1, 2].Value = "Name";
            worksheet.Cells[1, 3].Value = "Is Active";
            worksheet.Cells[1, 4].Value = "Created Date";
            worksheet.Cells["A1:D1"].AutoFilter = true;
            // Add data rows
            for (int i = 0; i < regions.Count; i++)
            {
                worksheet.Cells[i + 2, 1].Value = regions[i].Code; // Code column
                worksheet.Cells[i + 2, 2].Value = regions[i].Name; // Name column
                worksheet.Cells[i + 2, 3].Value = regions[i].IsActive ? "Yes" : "No"; // IsActive column
                worksheet.Cells[i + 2, 4].Value = regions[i].CreatedDate.ToString("dd-MM-yyyy"); // CreatedDate column
                worksheet.Cells[i + 2, 4].Style.Numberformat.Format = "dd-MM-yyyy";
            }

            // Auto-fit columns
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            // Return the Excel file as a byte array
            return package.GetAsByteArray();
        }
    }
}
