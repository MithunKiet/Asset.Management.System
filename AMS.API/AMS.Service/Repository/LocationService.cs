using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.MappingDto;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.Request;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Entities.Mapping;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using AMS.Service.IRepository;
using AutoMapper;
using Dapper;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Repository
{
    public class LocationService : ILocationService
    {
        private readonly IConfiguration _config;
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpCtx;
        private readonly IdentityContextDto _identityContex;
        public LocationService(ApplicationDbContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpCtx, IdentityContextDto identityContex)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpCtx = httpCtx;
            _identityContex = identityContex;
        }

        public async Task<Response<LocationMasterDto>> CreateLocationAsync(LocationMasterDto locationMaster, string userId)
        {
            int status = 0; string message = string.Empty;

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", locationMaster.Id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
            queryParameters.Add("@Name", locationMaster.Name);
            queryParameters.Add("@Code", locationMaster.Code);
            queryParameters.Add("@CreatedBy", userId);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(sql: "SP_ManageLocation", param: queryParameters, commandType: CommandType.StoredProcedure);
                status = queryParameters.Get<int>("Status");
                message = queryParameters.Get<string>("Message");
                locationMaster.Id = queryParameters.Get<int>("Id");
            }
            return new Response<LocationMasterDto>(locationMaster, status == 1, message: message);

        }

        public async Task<Response<LocationMasterDto>> CreateBranchLocationMappingAsync(LocationCreateDto locationDto, string userId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync(); // Ensure atomicity

            try
            {

                // Step 2: Create Location
                var locationMasterDto = new LocationMasterDto
                {
                    Name = locationDto.Location,
                    Code = await GenerateUniqueLocationCodeAsync()
                };

                var createdLocationResponse = await CreateLocationAsync(locationMasterDto, userId);

                if (createdLocationResponse?.Data == null)
                {
                    return new Response<LocationMasterDto>(null, false, "Failed to create location.");
                }

                int locationId = createdLocationResponse.Data.Id;

                // Step 3: Check if mapping already exists
                bool mappingExists = await _context.BranchLocationMappings
                    .AnyAsync(bl => bl.LocationId == locationId && bl.BranchId == locationDto.BranchId);

                if (mappingExists)
                {
                    return new Response<LocationMasterDto>(createdLocationResponse.Data, false, "Mapping already exists.");
                }

                // Step 4: Create Branch-Location Mapping
                var newMapping = new BranchLocationMapping
                {
                    BranchId = locationDto.BranchId,
                    LocationId = locationId,

                };

                _context.BranchLocationMappings.Add(newMapping);
                int rowsAffected = await _context.SaveChangesAsync();

                if (rowsAffected > 0)
                {
                    await transaction.CommitAsync();
                    return new Response<LocationMasterDto>(createdLocationResponse.Data, true, "Branch-Location mapping created successfully.");
                }

                return new Response<LocationMasterDto>(null, false, "Failed to create mapping.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                // Log the exception properly (use a logging framework like Serilog)
                Console.Error.WriteLine($"Error: {ex.Message}");
                return new Response<LocationMasterDto>(null, false, "An error occurred while creating the mapping.");
            }
        }

        private async Task<string> GenerateUniqueLocationCodeAsync()
        {
            int count = await _context.LocationMasters.CountAsync() + 1;
            return "LCN" + count.ToString("D4");
        }

        public async Task<Response<List<LocationDto>>> GetLocationAsync()
        {
            // Query the database for non-deleted Division
            var locations = await (from b in _context.LocationMasters
                                   where !b.IsDeleted
                                   select new LocationDto
                                   {
                                       Id = b.Id,
                                       Name = b.Name,
                                       Code = b.Code,
                                       IsActive = b.IsActive,
                                       DisplayOrder = b.DisplayOrder,
                                       CreatedDate = b.CreatedDate
                                   }).ToListAsync();
            var message = locations.Count != 0 ? $"Number of location(s) found: {locations.Count}" : "No location found.";
            return new Response<List<LocationDto>>(locations, locations.Count != 0, message: message);
        }



        public async Task<Response<List<LocationDto>>> GetActivteLocationAsync()
        {
            // Query the database for non-deleted Division
            var locations = await (from b in _context.LocationMasters
                                   where !b.IsDeleted && b.IsActive
                                   select new LocationDto
                                   {
                                       Id = b.Id,
                                       Name = b.Name,
                                       Code = b.Code,
                                       IsActive = b.IsActive,
                                       DisplayOrder = b.DisplayOrder,
                                       CreatedDate = b.CreatedDate
                                   }).ToListAsync();
            var message = locations.Count != 0 ? $"Number of location(s) found: {locations.Count}" : "No location found.";
            return new Response<List<LocationDto>>(locations, locations.Count != 0, message: message);
        }

        public async Task<Response<LocationDto>> UpdateLocationStatusAsync(int id, int userId)
        {
            var locationDb = await _context.LocationMasters.Where(r => r.Id == id && !r.IsDeleted).FirstOrDefaultAsync();
            if (locationDb == null)
            {
                return new Response<LocationDto>(null, false, message: "No location found.");
            }
            locationDb.IsActive = !locationDb.IsActive;
            locationDb.UpdatedBy = userId;
            locationDb.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var locationDto = new LocationDto
            {
                Id = locationDb.Id,
                Name = locationDb.Name,
                IsActive = locationDb.IsActive,

            };
            return new Response<LocationDto>(locationDto, true, message: "location status updated successfully.");
        }

        public async Task<Response<LocationDto>> DeleteLocationAsync(int id, int userId)
        {
            var locationDb = await _context.LocationMasters.Where(r => r.Id == id).FirstOrDefaultAsync();
            if (locationDb == null)
            {
                return new Response<LocationDto>(null, false, message: "No location found.");
            }
            locationDb.IsActive = false;
            locationDb.IsDeleted = true;
            locationDb.DeletedBy = userId;
            locationDb.DeletedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new Response<LocationDto>(null, true, message: "location deleted successfully.");
        }

        public async Task<byte[]> ExcelExportAsync()
        {
            var location = await _context.LocationMasters
                .Where(r => !r.IsDeleted)
                .Select(r => new LocationDto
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
            var worksheet = package.Workbook.Worksheets.Add("Location");

            // Add header row
            worksheet.Cells[1, 1].Value = "Code";
            worksheet.Cells[1, 2].Value = "Name";
            worksheet.Cells[1, 3].Value = "Is Active";
            worksheet.Cells[1, 4].Value = "Created Date";
            worksheet.Cells["A1:D1"].AutoFilter = true;
            // Add data rows
            for (int i = 0; i < location.Count; i++)
            {
                worksheet.Cells[i + 2, 1].Value = location[i].Code; // Code column
                worksheet.Cells[i + 2, 2].Value = location[i].Name; // Name column
                worksheet.Cells[i + 2, 3].Value = location[i].IsActive ? "Yes" : "No"; // IsActive column
                worksheet.Cells[i + 2, 4].Value = location[i].CreatedDate.ToString("dd-MM-yyyy"); // CreatedDate column
                worksheet.Cells[i + 2, 4].Style.Numberformat.Format = "dd-MM-yyyy";
            }

            // Auto-fit columns
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            // Return the Excel file as a byte array
            return package.GetAsByteArray();
        }

        public async Task<PagedList<LocationDto>> RetrievePaginatedLocationsAsync(BrandParams locationsParams)
        {
            locationsParams.PageIndex = locationsParams.PageIndex > 0 ? locationsParams.PageIndex : 1;
            locationsParams.PageSize = locationsParams.PageSize > 0 ? locationsParams.PageSize : 10;

            // Construct the base query with filters applied directly
            var query = _context.LocationMasters
                .Where(r => !r.IsDeleted &&
                    (string.IsNullOrWhiteSpace(locationsParams.Name) || r.Name.Contains(locationsParams.Name)) &&
                    (string.IsNullOrWhiteSpace(locationsParams.Code) || r.Code.Contains(locationsParams.Code)));

            // Apply sorting based on the Sort parameter, with a default fallback
            query = locationsParams.Sort?.ToLower() switch
            {
                "name" => query.OrderBy(r => r.Name),
                "code" => query.OrderBy(r => r.Code),
                "createddate" => query.OrderBy(r => r.CreatedDate),
                _ => query.OrderBy(r => r.DisplayOrder) // Default sort
            };

            // Project directly to BrandDto to minimize data transfer
            var locationDtoQuery = query.Select(r => new LocationDto
            {
                Id = r.Id,
                Name = r.Name,
                Code = r.Code,
                IsActive = r.IsActive,
                DisplayOrder = r.DisplayOrder,
                CreatedDate = r.CreatedDate
            });

            // Use the PagedList.CreateAsync method for pagination
            return await PagedList<LocationDto>.CreateAsync(
                locationDtoQuery,
                locationsParams.PageIndex,
                locationsParams.PageSize
            );
        }

        public async Task<Response<BranchLocationMapping>> CreateLocationBranchMappingAsync(BranchLocationRequestDto locationBranchRequestDto)
        {
            if (locationBranchRequestDto is null)
                return new Response<BranchLocationMapping>(null, false, "Invalid request: location branch request cannot be null.");

            var existingMapping = await _context.BranchLocationMappings
                .AsNoTracking()
                .FirstOrDefaultAsync(ab => ab.LocationId == locationBranchRequestDto.LocationId && ab.BranchId == locationBranchRequestDto.BranchId);

            if (existingMapping is not null)
                return new Response<BranchLocationMapping>(existingMapping, false, "location has already been mapped to selected branch");

            var newMapping = new BranchLocationMapping { LocationId = locationBranchRequestDto.LocationId, BranchId = locationBranchRequestDto.BranchId };
            await _context.BranchLocationMappings.AddAsync(newMapping);
            await _context.SaveChangesAsync();

            return new Response<BranchLocationMapping>(newMapping, true, "The location branch mapping has been created successfully.");
        }

        public async Task<Response<List<BranchLocationDto>>> GetLocationByBranchAsync(int branchId)
        {
            var query = await _context.BranchLocationMappings
                .Where(blm => blm.BranchId == branchId)
                .Join(_context.BranchMasters
                        .Where(bm => !bm.IsDeleted && bm.IsActive),
                      blm => blm.BranchId,
                      bm => bm.Id,
                      (blm, bm) => new { blm, bm })
                .Join(_context.LocationMasters
                        .Where(lm => !lm.IsDeleted && lm.IsActive),
                      temp => temp.blm.LocationId,
                      lm => lm.Id,
                      (temp, lm) => new BranchLocationDto
                      {
                          BranchId = temp.blm.BranchId,
                          BranchCode = temp.bm.Code,
                          BranchName = temp.bm.Name,
                          LocationId = temp.blm.LocationId,
                          LocationCode = lm.Code,
                          LocationName = lm.Name
                      })
                .ToListAsync();

            // Generate meaningful response message
            var message = query.Any()
                ? $"Number of locations found: {query.Count}"
                : "No locations found.";

            return new Response<List<BranchLocationDto>>(query, query.Any(), message);
        }


        public async Task<Response<List<LocationDto>>> GetLocationsForLogisticsAsync()
        {
            // 🔹 Step 1: Get all location IDs mapped to the user's department
            var mappedLocationIds = await _context.DepartmentLocationMappings
                .Where(x => x.DepartmentId == _identityContex.DepartmentId)
                .Select(x => x.LocationId)
                .ToListAsync();

            // 🔹 Step 2: Fetch only those locations which are mapped & not deleted
            var locations = await _context.LocationMasters
                .Where(loc => mappedLocationIds.Contains(loc.Id) && !loc.IsDeleted)
                .Select(loc => new LocationDto
                {
                    Id = loc.Id,
                    Name = loc.Name,
                    Code = loc.Code,
                    IsActive = loc.IsActive,
                    DisplayOrder = loc.DisplayOrder,
                    CreatedDate = loc.CreatedDate
                })
                .OrderBy(loc => loc.DisplayOrder)
                .ToListAsync();

            // 🔹 Step 3: Prepare response
            string message = locations.Any()
          ? $"Number of location(s) found: {locations.Count}"
          : "No location found for this department.";

            return new Response<List<LocationDto>>(locations, locations.Any(), message);
        }
    }
}
