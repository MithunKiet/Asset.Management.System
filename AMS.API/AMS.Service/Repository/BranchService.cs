using AMS.DataAccess.Data;
using AMS.Model.Dto.MappingDto;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Entities.Mapping;
using AMS.Model.Response;
using AMS.Service.IRepository;
using AutoMapper;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Repository
{
    public class BranchService(ApplicationDbContext context, IConfiguration config, ILogger<BranchService> logger) : IBranchService
    {
        private readonly IConfiguration _config = config;
        private readonly ILogger<BranchService> _logger = logger;
        private readonly ApplicationDbContext _context = context;
        private readonly IDbConnection _db = new SqlConnection(config.GetConnectionString("DefaultConnection"));

        public async Task<Response<BranchMasterDto>> CreateBranchAsync(BranchMasterDto branch, string userId)
        {
            int status = 0; string message = string.Empty;

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", branch.Id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
            queryParameters.Add("@Name", branch.Name);
            queryParameters.Add("@Code", branch.Code);
            queryParameters.Add("@RegionId", branch.RegionId);
            queryParameters.Add("@StateId", branch.StateId);
            queryParameters.Add("@CreatedBy", userId);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(sql: "SP_ManageBranch", param: queryParameters, commandType: CommandType.StoredProcedure);
                status = queryParameters.Get<int>("Status");
                message = queryParameters.Get<string>("Message");
                branch.Id = queryParameters.Get<int>("Id");
            }
            return new Response<BranchMasterDto>(branch, status == 1, message: message);

        }

        public async Task<Response<List<BranchDto>>> GetBranchAsync()
        {
            _logger.LogInformation("Starting execution of GetBranchAsync method.");

            try
            {
                _logger.LogInformation("Querying the database for non-deleted branches.");

                var branches = await (from b in _context.BranchMasters
                                      join r in _context.RegionMasters on b.RegionId equals r.Id
                                      join s in _context.StateMasters on b.StateId equals s.Id
                                      where !b.IsDeleted
                                      select new BranchDto
                                      {
                                          Id = b.Id,
                                          Name = b.Name,
                                          Code = b.Code,
                                          RegionId = b.RegionId,
                                          Region = r.Name,
                                          StateId = b.StateId,
                                          State = s.Name,
                                          IsActive = b.IsActive,
                                          DisplayOrder = b.DisplayOrder,
                                          CreatedDate = b.CreatedDate
                                      }).ToListAsync();

                _logger.LogInformation("Database query executed successfully.");

                var message = branches.Count != 0
                    ? $"Number of branch(s) found: {branches.Count}"
                    : "No branch found.";

                _logger.LogInformation(message);

                return new Response<List<BranchDto>>(branches, branches.Count != 0, message: message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while executing GetBranchAsync.");
                throw; // Re-throw the exception to be handled by the calling code or global exception handler
            }
            finally
            {
                _logger.LogInformation("Execution of GetBranchAsync method completed.");
            }
        }

        public async Task<Response<List<BranchDto>>> GetActivteBranchAsync()
        {
            _logger.LogInformation("Starting execution of GetActivteBranchAsync method.");

            try
            {
                _logger.LogInformation("Querying the database for non-deleted branches.");

                var branches = await (from b in _context.BranchMasters
                                      join r in _context.RegionMasters on b.RegionId equals r.Id
                                      join s in _context.StateMasters on b.StateId equals s.Id
                                      where !b.IsDeleted && b.IsActive == true
                                      select new BranchDto
                                      {
                                          Id = b.Id,
                                          Name = b.Name,
                                          Code = b.Code,
                                          RegionId = b.RegionId,
                                          Region = r.Name,
                                          StateId = b.StateId,
                                          State = s.Name,
                                          IsActive = b.IsActive,
                                          DisplayOrder = b.DisplayOrder,
                                          CreatedDate = b.CreatedDate
                                      }).ToListAsync();

                _logger.LogInformation("Database query executed successfully.");

                var message = branches.Count != 0
                    ? $"Number of branch(s) found: {branches.Count}"
                    : "No branch found.";

                _logger.LogInformation(message);
                return new Response<List<BranchDto>>(branches, branches.Count != 0, message: message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while executing GetActivteBranchAsync.");
                throw; // Re-throw the exception to be handled by the calling code or global exception handler
            }
            finally
            {
                _logger.LogInformation("Execution of GetBranchAsync method completed.");
            }
        }


        public async Task<Response<BranchDto>> UpdateBranchStatusAsync(int id, int userId)
        {
            var branchDb = await _context.BranchMasters.Where(r => r.Id == id && !r.IsDeleted).FirstOrDefaultAsync();
            if (branchDb == null)
            {
                return new Response<BranchDto>(null, false, message: "No branch found.");
            }
            branchDb.IsActive = !branchDb.IsActive;
            branchDb.UpdatedBy = userId;
            branchDb.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var branchDto = new BranchDto
            {
                Id = branchDb.Id,
                Name = branchDb.Name,
                IsActive = branchDb.IsActive,

            };
            return new Response<BranchDto>(branchDto, true, message: "branch status updated successfully.");
        }

        public async Task<Response<BranchDto>> DeleteBranchAsync(int id, int userId)
        {
            var branchDb = await _context.BranchMasters.Where(r => r.Id == id).FirstOrDefaultAsync();
            if (branchDb == null)
            {
                return new Response<BranchDto>(null, false, message: "No branch found.");
            }
            branchDb.IsActive = false;
            branchDb.IsDeleted = true;
            branchDb.DeletedBy = userId;
            branchDb.DeletedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new Response<BranchDto>(null, true, message: "branch deleted successfully.");
        }

        public async Task<byte[]> ExcelExportAsync()
        {
            var branchs = await _context.BranchMasters
                           .Where(r => !r.IsDeleted)
                           .Join(_context.RegionMasters,
                            branch => branch.RegionId,
                            region => region.Id,
                            (branch, region) => new { branch, region })
                           .Join(_context.StateMasters,
                              temp => temp.branch.StateId,
                              state => state.Id,
                              (temp, state) => new BranchDto
                              {
                                  Id = temp.branch.Id,
                                  Name = temp.branch.Name,
                                  Code = temp.branch.Code,
                                  Region = temp.region.Name, // Assuming RegionMasters has a 'Name' field
                                  State = state.Name //
                              }).ToListAsync();


            // Create an Excel package
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Branchs");

            // Add header row
            worksheet.Cells[1, 1].Value = "Code";
            worksheet.Cells[1, 2].Value = "Name";
            worksheet.Cells[1, 3].Value = "Region";
            worksheet.Cells[1, 4].Value = "State";
            worksheet.Cells[1, 5].Value = "Is Active";
            worksheet.Cells[1, 6].Value = "Created Date";
            worksheet.Cells["A1:D1"].AutoFilter = true;
            // Add data rows
            for (int i = 0; i < branchs.Count; i++)
            {
                worksheet.Cells[i + 2, 1].Value = branchs[i].Code; // Code column
                worksheet.Cells[i + 2, 2].Value = branchs[i].Name; // Name column
                worksheet.Cells[i + 2, 3].Value = branchs[i].Region; // Name column
                worksheet.Cells[i + 2, 4].Value = branchs[i].State; // Name column
                worksheet.Cells[i + 2, 5].Value = branchs[i].IsActive ? "Yes" : "No"; // IsActive column
                worksheet.Cells[i + 2, 6].Value = branchs[i].CreatedDate.ToString("dd-MM-yyyy"); // CreatedDate column
                worksheet.Cells[i + 2, 7].Style.Numberformat.Format = "dd-MM-yyyy";
            }
            // Auto-fit columns
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            // Return the Excel file as a byte array
            return package.GetAsByteArray();

        }

        public async Task<Response<List<BranchLocationMappingDto>>> GetMappedLocationsByBranchAsync(int branchId)
        {
            const string procedureName = "SP_GetLocationsMappedToBranch";
            var parameters = new DynamicParameters();
            parameters.Add("@BranchId", branchId);

            var result = (await _db.QueryAsync<BranchLocationMappingDto>(
                    procedureName,
                    parameters,
                    commandType: CommandType.StoredProcedure
                )).ToList();

            return new Response<List<BranchLocationMappingDto>>(result, 1 == 1, message: "Data fetched successfully.");


        }

        public async Task<Response<object>> CreateBranchLocationMappingAsync(IEnumerable<BranchLocationRequestDto> branchLocations)
        {
            if (branchLocations == null || !branchLocations.Any())
                return new Response<object>(null, false, "Invalid request: mapping list cannot be null or empty.");

            int branchId = branchLocations.First().BranchId;

            // Delete existing mappings
            await _context.BranchLocationMappings
                .Where(m => m.BranchId == branchId)
                .ExecuteDeleteAsync();

            // Prepare new distinct mappings
            var newMappings = branchLocations
                .DistinctBy(x => x.LocationId)
                .Select(dto => new BranchLocationMapping
                {
                    BranchId = dto.BranchId,
                    LocationId = dto.LocationId
                }).ToList();

            await _context.BranchLocationMappings.AddRangeAsync(newMappings);
            await _context.SaveChangesAsync();

            var branchName = await _context.BranchMasters
                .Where(b => b.Id == branchId)
                .Select(b => b.Name)
                .FirstOrDefaultAsync();

            return new Response<object>(
                null,
                true,
                $"All mappings for Branch {branchName} were replaced successfully. Total added: {newMappings.Count}"
            );
        }

    }
}
