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
    public class DivisionService : IDivisionService
    {
        private readonly IConfiguration _config;
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpCtx;


        public DivisionService(ApplicationDbContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpCtx)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpCtx = httpCtx;
        }

        public async Task<Response<DivisionMasterDto>> CreateDivisionAsync(DivisionMasterDto state, string userId)
        {
            int status = 0; string message = string.Empty;

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Id", state.Id, dbType: DbType.Int32, direction: ParameterDirection.InputOutput);
            queryParameters.Add("@Name", state.Name);
            queryParameters.Add("@Code", state.Code);
            queryParameters.Add("@CreatedBy", userId);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 200);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(sql: "SP_ManageDivision", param: queryParameters, commandType: CommandType.StoredProcedure);
                status = queryParameters.Get<int>("Status");
                message = queryParameters.Get<string>("Message");
                state.Id = queryParameters.Get<int>("Id");
            }
            return new Response<DivisionMasterDto>(state, status == 1, message: message);

        }

        public async Task<Response<List<DivisionDto>>> GetDivisionAsync()
        {
            // Query the database for non-deleted Division
            var divisions = await (from b in _context.DivisionMasters
                                   where !b.IsDeleted
                                   select new DivisionDto
                                   {
                                       Id = b.Id,
                                       Name = b.Name,
                                       Code = b.Code,
                                       IsActive = b.IsActive,
                                       DisplayOrder = b.DisplayOrder
                                   }).ToListAsync();
            var message = divisions.Count != 0 ? $"Number of division(s) found: {divisions.Count}" : "No division found.";
            return new Response<List<DivisionDto>>(divisions, divisions.Count != 0, message: message);
        }

        public async Task<Response<DivisionDto>> UpdateDivisionStatusAsync(int id, int userId)
        {
            var divisionDb = await _context.DivisionMasters.Where(r => r.Id == id && !r.IsDeleted).FirstOrDefaultAsync();
            if (divisionDb == null)
            {
                return new Response<DivisionDto>(null, false, message: "No division found.");
            }
            divisionDb.IsActive = !divisionDb.IsActive;
            divisionDb.UpdatedBy = userId;
            divisionDb.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var divisionDto = new DivisionDto
            {
                Id = divisionDb.Id,
                Name = divisionDb.Name,
                IsActive = divisionDb.IsActive,

            };
            return new Response<DivisionDto>(divisionDto, true, message: "division status updated successfully.");
        }

        public async Task<Response<DivisionDto>> DeleteDivisionAsync(int id, int userId)
        {
            var divisionDb = await _context.DivisionMasters.Where(r => r.Id == id).FirstOrDefaultAsync();
            if (divisionDb == null)
            {
                return new Response<DivisionDto>(null, false, message: "No division found.");
            }
            divisionDb.IsActive = false;
            divisionDb.IsDeleted = true;
            divisionDb.DeletedBy = userId;
            divisionDb.DeletedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new Response<DivisionDto>(null, true, message: "division deleted successfully.");
        }

        public async Task<byte[]> ExcelExportAsync()
        {
            var division = await _context.DivisionMasters
                 .Where(r => !r.IsDeleted)
                 .Select(r => new DivisionDto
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
            var worksheet = package.Workbook.Worksheets.Add("Division");

            // Add header row
            worksheet.Cells[1, 1].Value = "Code";
            worksheet.Cells[1, 2].Value = "Name";
            worksheet.Cells[1, 3].Value = "Is Active";
            worksheet.Cells[1, 4].Value = "Created Date";
            worksheet.Cells["A1:D1"].AutoFilter = true;
            // Add data rows
            for (int i = 0; i < division.Count; i++)
            {
                worksheet.Cells[i + 2, 1].Value = division[i].Code; // Code column
                worksheet.Cells[i + 2, 2].Value = division[i].Name; // Name column
                worksheet.Cells[i + 2, 3].Value = division[i].IsActive ? "Yes" : "No"; // IsActive column
                worksheet.Cells[i + 2, 4].Value = division[i].CreatedDate.ToString("dd-MM-yyyy"); // CreatedDate column
                worksheet.Cells[i + 2, 4].Style.Numberformat.Format = "dd-MM-yyyy";
            }

            // Auto-fit columns
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            // Return the Excel file as a byte array
            return package.GetAsByteArray();
        }
    }
}
