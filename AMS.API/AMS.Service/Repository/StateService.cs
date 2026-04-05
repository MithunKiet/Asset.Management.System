using AMS.DataAccess.Data;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Pagging;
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
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Repository
{
    public class StateService : IStateService
    {
        private readonly IConfiguration _config;
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpCtx;


        public StateService(ApplicationDbContext context, IMapper mapper, IConfiguration config, IHttpContextAccessor httpCtx)
        {
            _context = context;
            _mapper = mapper;
            _config = config;
            _httpCtx = httpCtx;
        }
        public async Task<Response<StateMasterDto>> CreateStateAsync(StateMasterDto state, string userId)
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
                var results = await connection.ExecuteAsync(sql: "SP_ManageState", param: queryParameters, commandType: CommandType.StoredProcedure);
                status = queryParameters.Get<int>("Status");
                message = queryParameters.Get<string>("Message");
                state.Id = queryParameters.Get<int>("Id");
            }
            return new Response<StateMasterDto>(state, status == 1, message: message);

        }

        public async Task<Response<List<StateDto>>> GetStateAsync()
        {
            // Query the database for non-deleted states
            var states = await _context.StateMasters
                .Where(r => !r.IsDeleted)
                .Select(r => new StateDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Code = r.Code,
                    IsActive = r.IsActive,
                    DisplayOrder = r.DisplayOrder,
                    CreatedDate = r.CreatedDate
                }).OrderBy(r => r.Name).ToListAsync();
            var message = states.Count != 0 ? $"Number of state(s) found: {states.Count}" : "No states found.";

            return new Response<List<StateDto>>(states, states.Count != 0, message: message);

        }
        public async Task<Response<List<StateDto>>> GetActiveStateAsync()
        {
            // Query the database for non-deleted states
            var states = await _context.StateMasters
                .Where(r => !r.IsDeleted && r.IsActive==true)
                .Select(r => new StateDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Code = r.Code,
                    IsActive = r.IsActive,
                    DisplayOrder = r.DisplayOrder,
                    CreatedDate = r.CreatedDate
                }).OrderBy(r=>r.Name).ToListAsync();
            var message = states.Count != 0 ? $"Number of state(s) found: {states.Count}" : "No states found.";

            return new Response<List<StateDto>>(states, states.Count != 0, message: message);

        }

        public async Task<Response<StateDto>> UpdateStateStatusAsync(int id, int userId)
        {
            var stateDb = await _context.StateMasters.Where(r => r.Id == id && !r.IsDeleted).FirstOrDefaultAsync();
            if (stateDb == null)
            {
                return new Response<StateDto>(null, false, message: "No state found.");
            }
            stateDb.IsActive = !stateDb.IsActive;
            stateDb.UpdatedBy = userId;
            stateDb.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var StateDto = new StateDto
            {
                Id = stateDb.Id,
                Name = stateDb.Name,
                IsActive = stateDb.IsActive,

            };
            return new Response<StateDto>(StateDto, true, message: "state status updated successfully.");
        }

        public async Task<Response<StateDto>> DeleteStateAsync(int id, int userId)
        {
            var stateDb = await _context.StateMasters.Where(r => r.Id == id).FirstOrDefaultAsync();
            if (stateDb == null)
            {
                return new Response<StateDto>(null, false, message: "No state found.");
            }
            stateDb.IsActive = false;
            stateDb.IsDeleted = true;
            stateDb.DeletedBy = userId;
            stateDb.DeletedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new Response<StateDto>(null, true, message: "state deleted successfully.");
        }

        public async Task<byte[]> ExcelExportAsync()
        {
            var states = await _context.StateMasters
                 .Where(r => !r.IsDeleted)
                 .Select(r => new StateDto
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
            var worksheet = package.Workbook.Worksheets.Add("States");

            // Add header row
            worksheet.Cells[1, 1].Value = "Code";
            worksheet.Cells[1, 2].Value = "Name";
            worksheet.Cells[1, 3].Value = "Is Active";
            worksheet.Cells[1, 4].Value = "Created Date";
            worksheet.Cells["A1:D1"].AutoFilter = true;
            // Add data rows
            for (int i = 0; i < states.Count; i++)
            {
                worksheet.Cells[i + 2, 1].Value = states[i].Code; // Code column
                worksheet.Cells[i + 2, 2].Value = states[i].Name; // Name column
                worksheet.Cells[i + 2, 3].Value = states[i].IsActive ? "Yes" : "No"; // IsActive column
                worksheet.Cells[i + 2, 4].Value = states[i].CreatedDate.ToString("dd-MM-yyyy"); // CreatedDate column
                worksheet.Cells[i + 2, 4].Style.Numberformat.Format = "dd-MM-yyyy";
            }

            // Auto-fit columns
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            // Return the Excel file as a byte array
            return package.GetAsByteArray();
        }
    }
}
