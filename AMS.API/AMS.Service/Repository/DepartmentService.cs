using AMS.DataAccess.Data;
using AMS.Model.Dto;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Entities.Dto;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using AMS.Service.IRepository;
using Dapper;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml;
using System.Data;
using static Dapper.SqlMapper;

namespace AMS.Service.Repository
{
    public class DepartmentService(ApplicationDbContext context, IdentityContextDto identityContext, IConfiguration config, UtilityService utilityService) : IDepartmentService
    {
        private readonly IConfiguration _config = config;
        private readonly ApplicationDbContext _context = context;
        private readonly UtilityService _utilityService = utilityService;
        private readonly IdentityContextDto _identityContext = identityContext;
        private readonly IDbConnection _db = new SqlConnection(config.GetConnectionString("DefaultConnection"));


        public async Task<Response<DepartmentMasterDto>> CreateDepartmentAsync(DepartmentMasterDto department, string userId)
        {
            int status = 0; string message = string.Empty;

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", department.Id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
            queryParameters.Add("@Name", department.Name);
            queryParameters.Add("@Code", department.Code);
            queryParameters.Add("@CreatedBy", userId);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(sql: "SP_ManageDepartment", param: queryParameters, commandType: CommandType.StoredProcedure);
                status = queryParameters.Get<int>("Status");
                message = queryParameters.Get<string>("Message");
                department.Id = queryParameters.Get<int>("Id");
            }
            return new Response<DepartmentMasterDto>(department, status == 1, message: message);

        }

        public async Task<Response<List<DepartmentDto>>> GetDepartmentAsync()
        {
            // Query the database for non-deleted department
            var departments = await (from b in _context.DepartmentMasters
                                     where !b.IsDeleted
                                     select new DepartmentDto
                                     {
                                         Id = b.Id,
                                         Name = b.Name,
                                         Code = b.Code,
                                         IsActive = b.IsActive,
                                         DisplayOrder = b.DisplayOrder,
                                         CreatedDate = b.CreatedDate
                                     }).ToListAsync();

            var message = departments.Count != 0 ? $"Number of department(s) found: {departments.Count}" : "No department found.";

            return new Response<List<DepartmentDto>>(departments, departments.Count != 0, message: message);

        }

        public async Task<Response<List<OrganizationDepartmentDto>>> GetDepartmentByOrgAsync(string userId)
        {
            try { 
            var user = await _utilityService.GetUserByIdAsync(userId);
            if (user == null)
            {
                return new Response<List<OrganizationDepartmentDto>>(null, false, "User not found.");
            }
            var organizationId = user.OrganizationId;
            // Query the database for non-deleted department
            var departments = await _context.OrganizationDepartmentMappings
                    .Where(mapping => mapping.OrganizationId == organizationId)
                    .Join(_context.OrganizationMasters
                            .Where(org => !org.IsDeleted && org.IsActive),
                        mapping => mapping.OrganizationId,
                        org => org.Id,
                        (mapping, org) => new { Mapping = mapping, Organization = org })
                    .Join(_context.DepartmentMasters
                            .Where(dept => !dept.IsDeleted && dept.IsActive),
                        temp => temp.Mapping.DepartmentId,
                        dept => dept.Id,
                        (temp, dept) => new OrganizationDepartmentDto
                        {
                            OrganizationId = temp.Mapping.OrganizationId,
                            OrganizationCode = temp.Organization.Code,
                            OrganizationName = temp.Organization.Name,
                            DepartmentId = temp.Mapping.DepartmentId,
                            DepartmentCode = dept.Code,
                            DepartmentName = dept.Name
                        })
                    .ToListAsync();
                var sql = departments.ToString(); 
                var message = departments.Count > 0
                    ? $"Found {departments.Count} department(s)"
                    : "No active departments found for the organization";

            return new Response<List<OrganizationDepartmentDto>>(
                   data: departments,
                   succeeded: true,
                   message: message
               );
            }
            catch (Exception ex)
            {
                return new Response<List<OrganizationDepartmentDto>>(
                    data: new List<OrganizationDepartmentDto>(),
                    succeeded: false,
                    message: $"Failed to retrieve departments: {ex.Message}"
                );
            }

        }

        public async Task<Response<List<DepartmentDto>>> GetDepartmentByUserContextAsync()
        {
            var models = new List<DepartmentDto>(); // Use a descriptive name for the list
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@UserId", _identityContext.UserId);
            queryParameters.Add("@OrganizationId", _identityContext.OrganizationId);
            queryParameters.Add("@DepartmentId", _identityContext.DepartmentId);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.QueryMultipleAsync(sql: "SP_GetDepartment", param: queryParameters, commandType: CommandType.StoredProcedure);
                models = results.Read<DepartmentDto>().ToList(); // Assuming SP_GetModel returns a list of ModelDto
            }
            var message = models.Count > 0 ? $"Number of model(s) found: {models.Count}" : "No assets found.";
            return new Response<List<DepartmentDto>>(models, models.Any(), message: message); // Return the list of models

        }

        public async Task<Response<DepartmentDto>> UpdateDepartmentStatusAsync(int id, int userId)
        {
            var department = await _context.DepartmentMasters.Where(r => r.Id == id && !r.IsDeleted).FirstOrDefaultAsync();
            if (department == null)
            {
                return new Response<DepartmentDto>(null, false, message: "No department found.");
            }
            department.IsActive = !department.IsActive;
            department.UpdatedBy = userId;
            department.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var DepartmentDto = new DepartmentDto
            {
                Id = department.Id,
                Name = department.Name,
                IsActive = department.IsActive,

            };
            return new Response<DepartmentDto>(DepartmentDto, true, message: "department status updated successfully.");
        }

        public async Task<Response<DepartmentDto>> DeleteDepartmentAsync(int id, int userId)
        {
            var department = await _context.DepartmentMasters.Where(r => r.Id == id).FirstOrDefaultAsync();
            if (department == null)
            {
                return new Response<DepartmentDto>(null, false, message: "No department found.");
            }
            department.IsActive = false;
            department.IsDeleted = true;
            department.DeletedBy = userId;
            department.DeletedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new Response<DepartmentDto>(null, true, message: "department deleted successfully.");
        }

        public async Task<byte[]> ExcelExportAsync()
        {
            var departmentIds = await _context.OrganizationDepartmentMappings
           .Where(o => o.OrganizationId == _identityContext.OrganizationId)
           .Select(o => o.DepartmentId)
           .ToListAsync();
            var departments = await _context.DepartmentMasters
                 .Where(r => !r.IsDeleted && departmentIds.Contains(r.Id))
                 .Select(r => new DepartmentDto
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
            var worksheet = package.Workbook.Worksheets.Add("Departments");

            // Add header row
            worksheet.Cells[1, 1].Value = "Code";
            worksheet.Cells[1, 2].Value = "Name";
            worksheet.Cells[1, 3].Value = "Is Active";
            worksheet.Cells[1, 4].Value = "Created Date";
            worksheet.Cells["A1:D1"].AutoFilter = true;
            // Add data rows
            for (int i = 0; i < departments.Count; i++)
            {
                worksheet.Cells[i + 2, 1].Value = departments[i].Code; // Code column
                worksheet.Cells[i + 2, 2].Value = departments[i].Name; // Name column
                worksheet.Cells[i + 2, 3].Value = departments[i].IsActive ? "Yes" : "No"; // IsActive column
                worksheet.Cells[i + 2, 4].Value = departments[i].CreatedDate.ToString("dd-MM-yyyy"); // CreatedDate column
                worksheet.Cells[i + 2, 4].Style.Numberformat.Format = "dd-MM-yyyy";
            }

            // Auto-fit columns
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            // Return the Excel file as a byte array
            return package.GetAsByteArray();
        }

        public async Task<PagedList<DepartmentDto>> RetrievePaginatedDepartmentsAsync(BrandParams departmentsParams)
        {
            departmentsParams.PageIndex = departmentsParams.PageIndex > 0 ? departmentsParams.PageIndex : 1;
            departmentsParams.PageSize = departmentsParams.PageSize > 0 ? departmentsParams.PageSize : 10;
            var departmentIds = await _context.OrganizationDepartmentMappings
             .Where(o => o.OrganizationId == _identityContext.OrganizationId)
             .Select(o => o.DepartmentId)
             .ToListAsync();
            // Construct the base query with filters applied directly
            var query = _context.DepartmentMasters
                .Where(r => !r.IsDeleted && departmentIds.Contains(r.Id) &&
                    (string.IsNullOrWhiteSpace(departmentsParams.Name) || r.Name.Contains(departmentsParams.Name)) &&
                    (string.IsNullOrWhiteSpace(departmentsParams.Code) || r.Code.Contains(departmentsParams.Code)));

            // Apply sorting based on the Sort parameter, with a default fallback
            query = departmentsParams.Sort?.ToLower() switch
            {
                "name" => query.OrderBy(r => r.Name),
                "code" => query.OrderBy(r => r.Code),
                "createddate" => query.OrderBy(r => r.CreatedDate),
                _ => query.OrderBy(r => r.DisplayOrder) // Default sort
            };

            // Project directly to BrandDto to minimize data transfer
            var departmentDtoQuery = query.Select(r => new DepartmentDto
            {
                Id = r.Id,
                Name = r.Name,
                Code = r.Code,
                IsActive = r.IsActive,
                DisplayOrder = r.DisplayOrder,
                CreatedDate = r.CreatedDate
            });

            // Use the PagedList.CreateAsync method for pagination
            return await PagedList<DepartmentDto>.CreateAsync(
                departmentDtoQuery,
                departmentsParams.PageIndex,
                departmentsParams.PageSize
            );
        }




        public async Task<Response<List<DepartmentDto>>> GetDepartmentsWithOrganizationMappingAsync()
        {
            const string sql = @"
                SELECT 
                    DM.Id, 
                    DM.Code, 
                    DM.Name, 
                    DM.IsActive, 
                    DM.DisplayOrder, 
                    DM.CreatedDate, 
                    ODM.OrganizationId 
                FROM DepartmentMasters DM
                LEFT JOIN OrganizationDepartmentMappings ODM 
                    ON DM.Id = ODM.DepartmentId AND ODM.OrganizationId = @OrganizationId
                WHERE DM.IsDeleted = 0
                ORDER BY DM.DisplayOrder ASC, DM.Name ASC";

            using var connection = _context.Database.GetDbConnection();

            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();

            var parameters = new DynamicParameters();
            parameters.Add("@OrganizationId", _identityContext.OrganizationId, DbType.Int32);

            IEnumerable<DepartmentDto> result;

            try
            {
                result = await connection.QueryAsync<DepartmentDto>(sql, parameters);
            }
            catch (Exception ex)
            {
                // You can replace this with your global logging mechanism
                // _logger.LogError(ex, "Error while fetching department mappings.");
                return new Response<List<DepartmentDto>>(null, false, "An error occurred while fetching department data.");
            }

            var departments = result.ToList();

            string message = departments.Any()
                ? $"Total department(s) found: {departments.Count}"
                : "No department found.";

            return new Response<List<DepartmentDto>>(departments, departments.Any(), message);
        }

        public async Task<Response<string>> MapDepartmentToOrganizationAsync(DepartmentMappingRequestDto request)
        {
            using var connection = _context.Database.GetDbConnection();
            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();

            using var transaction = connection.BeginTransaction();

            var parameters = new DynamicParameters();
            parameters.Add("@OrganizationId", _identityContext.OrganizationId);
            parameters.Add("@DepartmentId", request.DepartmentId);

            const string checkExistQuery = @"
            SELECT COUNT(1)
            FROM OrganizationDepartmentMappings
            WHERE OrganizationId = @OrganizationId AND DepartmentId = @DepartmentId";

            var existing = await connection.ExecuteScalarAsync<int>(checkExistQuery, parameters, transaction);

            if (existing > 0)
                return new Response<string>(null, false, "Mapping already exists.");

            const string insertQuery = @"
            INSERT INTO OrganizationDepartmentMappings (OrganizationId, DepartmentId)
            VALUES (@OrganizationId, @DepartmentId)";

            await connection.ExecuteAsync(insertQuery, parameters, transaction);

            await transaction.CommitAsync();

            return new Response<string>(null, true, "Mapping created successfully");
        }

        public async Task<Response<string>> UnmapDepartmentFromOrganizationAsync(DepartmentMappingRequestDto request)
        {
            using var connection = _context.Database.GetDbConnection();
            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();

            using var transaction = connection.BeginTransaction();

            var parameters = new DynamicParameters();
            parameters.Add("@OrganizationId", _identityContext.OrganizationId);
            parameters.Add("@DepartmentId", request.DepartmentId);

            const string checkExistQuery = @"
                SELECT COUNT(1)
                FROM OrganizationDepartmentMappings
                WHERE OrganizationId = @OrganizationId AND DepartmentId = @DepartmentId";

            var existing = await connection.ExecuteScalarAsync<int>(checkExistQuery, parameters, transaction);

            if (existing == 0)
                return new Response<string>(null, false, "Mapping does not exist.");


            const string deleteQuery = @"
                DELETE FROM OrganizationDepartmentMappings
                WHERE OrganizationId = @OrganizationId AND DepartmentId = @DepartmentId";

            await connection.ExecuteAsync(deleteQuery, parameters, transaction);

            await transaction.CommitAsync();

            return new Response<string>(null, true, "Mapping deleted successfully");
        }

        

    }
}
