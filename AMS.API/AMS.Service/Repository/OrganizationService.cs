using AMS.DataAccess.Data;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Response;
using AMS.Service.IRepository;
using AutoMapper;
using Dapper;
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
    public class OrganizationService : IOrganizationService
    {
        private readonly IConfiguration _config;
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpCtx;


        public OrganizationService(ApplicationDbContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpCtx)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpCtx = httpCtx;
        }

        public async Task<Response<OrganizationMasterDto>> CreateOrganizationAsync(OrganizationMasterDto organization, string userId)
        {
            int status = 0; string message = string.Empty;

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", organization.Id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
            queryParameters.Add("@Name", organization.Name);
            queryParameters.Add("@Code", organization.Code);
            queryParameters.Add("@CreatedBy", userId);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(sql: "SP_ManageOrganization", param: queryParameters, commandType: CommandType.StoredProcedure);
                status = queryParameters.Get<int>("Status");
                message = queryParameters.Get<string>("Message");
                organization.Id = queryParameters.Get<int>("Id");
            }
            return new Response<OrganizationMasterDto>(organization, status == 1, message: message);

        }

        public async Task<Response<List<OrganizationDto>>> GetOrganizationAsync()
        {
            // Query the database for non-deleted organizations
            var organizationes = await (from b in _context.OrganizationMasters
                                        where !b.IsDeleted
                                        select new OrganizationDto
                                        {
                                            Id = b.Id,
                                            Name = b.Name,
                                            Code = b.Code,
                                            IsActive = b.IsActive,
                                            DisplayOrder = b.DisplayOrder,
                                            CreatedDate = b.CreatedDate
                                        }).ToListAsync();

            var message = organizationes.Count != 0 ? $"Number of organization(s) found: {organizationes.Count}" : "No organization found.";
            return new Response<List<OrganizationDto>>(organizationes, organizationes.Count != 0, message: message);
        }
       
        public async Task<Response<List<OrganizationDepartmentDto>>> GetDepartmentByOrganizationAsync(int organizationId)
        {
            try
            {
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

        public async Task<Response<OrganizationDto>> UpdateOrganizationStatusAsync(int id, int userId)
        {
            var organizationDb = await _context.OrganizationMasters.Where(r => r.Id == id && !r.IsDeleted).FirstOrDefaultAsync();
            if (organizationDb == null)
            {
                return new Response<OrganizationDto>(null, false, message: "No organization found.");
            }
            organizationDb.IsActive = !organizationDb.IsActive;
            organizationDb.UpdatedBy = userId;
            organizationDb.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var OrganizationDto = new OrganizationDto
            {
                Id = organizationDb.Id,
                Name = organizationDb.Name,
                Code = organizationDb.Code,
                IsActive = organizationDb.IsActive,

            };
            return new Response<OrganizationDto>(OrganizationDto, true, message: "organization status updated successfully.");
        }

        public async Task<Response<OrganizationDto>> DeleteOrganizationAsync(int id, int userId)
        {
            var organizationDb = await _context.OrganizationMasters.Where(r => r.Id == id).FirstOrDefaultAsync();
            if (organizationDb == null)
            {
                return new Response<OrganizationDto>(null, false, message: "No organization found.");
            }
            organizationDb.IsActive = false;
            organizationDb.IsDeleted = true;
            organizationDb.DeletedBy = userId;
            organizationDb.DeletedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new Response<OrganizationDto>(null, true, message: "organization deleted successfully.");
        }

        public async Task<byte[]> ExcelExportAsync()
        {
            var organizatios = await _context.OrganizationMasters
                  .Where(r => !r.IsDeleted)
                  .Select(r => new OrganizationDto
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
            var worksheet = package.Workbook.Worksheets.Add("Organizatios");

            // Add header row
            worksheet.Cells[1, 1].Value = "Code";
            worksheet.Cells[1, 2].Value = "Name";
            worksheet.Cells[1, 3].Value = "Is Active";
            worksheet.Cells[1, 4].Value = "Created Date";
            worksheet.Cells["A1:D1"].AutoFilter = true;
            // Add data rows
            for (int i = 0; i < organizatios.Count; i++)
            {
                worksheet.Cells[i + 2, 1].Value = organizatios[i].Code; // Code column
                worksheet.Cells[i + 2, 2].Value = organizatios[i].Name; // Name column
                worksheet.Cells[i + 2, 3].Value = organizatios[i].IsActive ? "Yes" : "No"; // IsActive column
                worksheet.Cells[i + 2, 4].Value = organizatios[i].CreatedDate.ToString("dd-MM-yyyy"); // CreatedDate column
                worksheet.Cells[i + 2, 4].Style.Numberformat.Format = "dd-MM-yyyy";
            }

            // Auto-fit columns
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            // Return the Excel file as a byte array
            return package.GetAsByteArray();
        }

    }
}
