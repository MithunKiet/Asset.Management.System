using AMS.Model.Dto;
using AMS.Model.Dto.Request.Asset;
using AMS.Model.Response;
using AMS.Service.Repository;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace AMS.Service.Helper
{
    public static class AssetInventoryExcelImporter
    {
        #region 🔹 Public Factory Methodsc
        private static ILogger<InventoryService> _logger;
        public static void Initialize(ILoggerFactory loggerFactory)
        {
            _logger = (ILogger<InventoryService>)loggerFactory.CreateLogger(nameof(AssetInventoryExcelImporter));
        }

        public static Task<Response<object>> CreateDefaultAssetInventoryAsync(string requestNumber, bool updateSapAdminCode, string userId, IConfiguration config, UtilityService utilityService)
            => CreateAsync(requestNumber, updateSapAdminCode, userId, config, utilityService, "SP_ImportAssetInventories");

        public static Task<Response<object>> CreateLogisticsAssetInventoryAsync(
            string requestNumber, bool updateSapAdminCode, string userId, IConfiguration config, UtilityService utilityService)
            => CreateAsync(requestNumber, updateSapAdminCode, userId, config, utilityService, "SP_ImportAssetInventoriesLogistics");


        private static async Task<Response<object>> CreateAsync(string requestNumber, bool updateSapAdminCode, string userId, IConfiguration config, UtilityService utilityService, string storedProcedure)

        {

            // ============================================================
            // Step 1: Validate and fetch user details
            // ============================================================
            var user = await utilityService.GetUserByIdAsync(userId) 
                         ?? throw new InvalidOperationException("User not found.");


            int createdBy = int.TryParse(userId, out var parsedUserId) ? parsedUserId : 0;

            // ============================================================
            // Step 2: Prepare Stored Procedure parameters
            // ============================================================
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@RequestNumber", requestNumber, DbType.String);
            queryParameters.Add("@OrganizationId", user.OrganizationId, DbType.Int32);
            queryParameters.Add("@CreatedBy", createdBy, DbType.Int32);
            queryParameters.Add("@updateSapAdminCode", updateSapAdminCode, DbType.Boolean);
            queryParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
            queryParameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await using var connection = new SqlConnection(config.GetConnectionString("DefaultConnection"));
            await connection.OpenAsync().ConfigureAwait(false);

            try
            {
                // ============================================================
                // Step 3: Call Import Stored Procedure
                // ============================================================

                var result = await connection.QueryAsync<object>(

                    storedProcedure,
                    queryParameters,
                    commandType: CommandType.StoredProcedure
                    ).ConfigureAwait(false);

                var duplicateSerialNo = result.ToList();
                int status = queryParameters.Get<int>("@Status");
                string message = queryParameters.Get<string>("@Message");

                // ============================================================
                // Step 4: If Import succeeded, call Mapping SP
                // ============================================================
                //if (status == 1)
                //{
                //    var mapResponse = await MapImportedInventoryToUserAsync(requestNumber, user,connection, null)
                //                        .ConfigureAwait(false);

                //    if (!mapResponse.IsSucceeded)
                //        throw new Exception("Mapping failed after import.");
                //}

                return new Response<object>(duplicateSerialNo, status == 1, message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error importing asset inventory | RequestNumber={RequestNumber} | UserId={UserId}",
                    requestNumber, userId);

                return new Response<object>(null, false, $"Import failed. Error: {ex.Message}");
            }
        }
        private static async Task<Response<object>> MapImportedInventoryToUserAsync(string requestNumber, UserDetailDto user, DbConnection connection, DbTransaction transaction)
        {
             

            var parameters = new DynamicParameters();
            parameters.Add("@RequestNumber", requestNumber);
            parameters.Add("@CreatedBy", user.Id);
            parameters.Add("@OrganizationId", user.OrganizationId);

            try
            {
                int affectedRows = await connection.ExecuteAsync(
                    "SP_MapImportedInventoryToUser",
                    parameters,
                    commandType: CommandType.StoredProcedure,
                    transaction: transaction // abhi null pass ho raha hai
                ).ConfigureAwait(false);

                _logger.LogInformation(
                    "Mapping completed successfully | RequestNumber={RequestNumber} | RowsAffected={Rows}",
                    requestNumber, affectedRows);

                return new Response<object>(null, true, "Inventory allocation completed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error mapping imported inventory | RequestNumber={RequestNumber}", requestNumber);

                return new Response<object>(null, false, $"Error while mapping inventory: {ex.Message}");
            }
        }

        private static async Task<Response<AssetInventoryReqDto>> ExecuteAsync(IConfiguration config, string storedProcedure, DynamicParameters parameters, AssetInventoryReqDto asset)
        {
            await using var conn = new SqlConnection(config.GetConnectionString("DefaultConnection"));
            await conn.OpenAsync();

            await conn.ExecuteAsync(storedProcedure, parameters, commandType: CommandType.StoredProcedure);

            asset.Id = parameters.Get<int>("@Id");
            var status = parameters.Get<int>("@Status");
            var message = parameters.Get<string>("@Message");

            return new Response<AssetInventoryReqDto>(asset, status == 1, message);
        }
        #endregion
    }
}
