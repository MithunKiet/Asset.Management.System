using AMS.DataAccess.Data;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Entities.Masters;
using AMS.Model.Response;
using AMS.Service.IRepository;
using AutoMapper;
using Dapper;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Repository
{
    public class AppSettingService : IAppSettingService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;
        private readonly IMapper _mapper;

        public AppSettingService(ApplicationDbContext context, IConfiguration config, IMapper mapper)
        {
            _context = context;
            _config = config;
            _mapper = mapper;
        }

        public async Task<bool> GetSettingValueAsync(string key, string organizationId, string departmentId)
        {
            bool value = false;
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@OrganizationId", organizationId);
            queryParameters.Add("@DepartmentId", departmentId);
            queryParameters.Add("@Key", key);
            queryParameters.Add("@Value", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(sql: "SP_GetAppSettingValue", param: queryParameters, commandType: CommandType.StoredProcedure);
                value = queryParameters.Get<bool>("Value");
            }
            return value;
        }

        public bool GetSettingValue(string key, string organizationId, string departmentId)
        {
            bool value = false;
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@OrganizationId", organizationId);
            queryParameters.Add("@DepartmentId", departmentId);
            queryParameters.Add("@Key", key);
            queryParameters.Add("@Value", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                connection.OpenAsync();
                var results = connection.Execute(sql: "SP_GetAppSettingValue", param: queryParameters, commandType: CommandType.StoredProcedure);
                value = queryParameters.Get<bool>("Value");
            }
            return value;
        }

        public async Task<Response<List<AppSettingDto>>> GetDepartmentSettingValue(string key, int organizationId, int departmentId)
        {

            var asssettingsDb = await _context.AppSettings
                .Where(a => a.IsActive == true && a.IsDeleted == false && a.DepartmentId == departmentId && a.OrganizationId == organizationId).ToListAsync();
            var asssettings = _mapper.Map<List<AppSettingDto>>(asssettingsDb);
            var message = asssettings.Count != 0 ? $"Number of asssetting(s) found: {asssettings.Count}" : "No designation found.";
            return new Response<List<AppSettingDto>>(asssettings, asssettings.Count != 0, message: message);

        }

        public async Task<bool> GetDownTimeValue(string key, int organizationId, int departmentId)
        {
            bool value = false;
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@OrganizationId", organizationId);
            queryParameters.Add("@DepartmentId", departmentId);
            queryParameters.Add("@Key", key);
            queryParameters.Add("@Value", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            using (var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection")))
            {
                await connection.OpenAsync();
                var results = await connection.ExecuteAsync(sql: "SP_GetDownTimeValue", param: queryParameters, commandType: CommandType.StoredProcedure);
                value = queryParameters.Get<bool>("Value");
            }
            return value;
        }
    }
}
