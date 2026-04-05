using AMS.Model.Dto.Request.Asset;
using AMS.Model.Response;
using AMS.Service.Helper.Extension;
using AMS.Service.Repository;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Helper
{

    //public static class AssetInventoryCreator
    //{
    //    #region 🔹 Public Factory Methods

    //    public static Task<Response<AssetInventoryReqDto>> CreateForITAsync(
    //        AssetInventoryReqDto asset, string userId, IConfiguration config, UtilityService utilityService)
    //        => CreateAsync(asset, userId, config, utilityService, "SP_ManageAssetInventoryIT", includeAMC: false);

    //    public static Task<Response<AssetInventoryReqDto>> CreateForHRAsync(
    //        AssetInventoryReqDto asset, string userId, IConfiguration config, UtilityService utilityService)
    //        => CreateAsync(asset, userId, config, utilityService, "SP_ManageAssetInventoryHR", includeQuantity: true);

    //    public static Task<Response<AssetInventoryReqDto>> CreateForLogisticsAsync(
    //        AssetInventoryReqDto asset, string userId, IConfiguration config, UtilityService utilityService)
    //        => CreateAsync(asset, userId, config, utilityService, "SP_ManageAssetInventoryLogistics", includeQuantity: true, includeAMC: true);


    //    #endregion

    //    #region 🔹 Core Logic

    //    private static async Task<Response<AssetInventoryReqDto>> CreateAsync(AssetInventoryReqDto asset, string userId, IConfiguration config, UtilityService utilityService, string storedProcedure, bool includeQuantity = false, bool includeAMC = false)

    //    {
    //        var user = await utilityService.GetUserByIdAsync(userId)
    //                   ?? throw new InvalidOperationException("User not found.");

    //        var p = new DynamicParameters();
    //        p.Add("@Id", asset.Id, DbType.Int32, ParameterDirection.InputOutput);
    //        p.Add("@SAPCode", asset.SAPCode);
    //        p.Add("@AdminAssetCode", asset.AdminAssetCode);
    //        p.Add("@SerialNumber", asset.SerialNumber);

    //        if (includeQuantity)
    //            p.Add("@Quantity", asset.Quantity);

    //        p.Add("@PurchaseDate", asset.PurchaseDate);
    //        p.Add("@EndOfLifeDate", asset.EndOfLifeDate);
    //        p.Add("@OriginalValue", asset.OriginalValue);
    //        p.Add("@Warranty", asset.Warranty);
    //        p.Add("@OASCode", asset.OasCode);
    //        p.Add("@ConditionId", asset.ConditionId);
    //        //p.Add("@DisposedDate", asset.DisposedDate);
    //        p.Add("@AssetId", asset.AssetId);
    //        p.Add("@BrandId", asset.BrandId);
    //        p.Add("@ModelId", asset.ModelId);
    //        p.Add("@BranchId", asset.BranchId);
    //        p.Add("@LocationId", asset.LocationId);
    //        p.Add("@OwnershipId", asset.OwnershipId);
    //        p.Add("@AcquisitionTypeId", asset.AcquisitionTypeId);
    //        p.Add("@RegionId", asset.RegionId);
    //        p.Add("@WarehouseId", asset.WarehouseId);
    //        p.Add("@VendorId", asset.VendorId);
    //        p.Add("@DepartmentId", asset.DepartmentId);
    //        p.Add("@OrganizationId", user.OrganizationId);
    //        p.Add("@AssetStatusId", asset.AssetStatusId);
    //        p.Add("@IsSerialized ", asset.IsSerialized);

    //        if (includeAMC)
    //        {
    //            p.Add("@IsAMC", asset.IsAMC);
    //            p.Add("@AMCDate", asset.AMCDate);
    //        }

    //        p.Add("@Remark", asset.Remarks);
    //        p.Add("@CreatedBy", userId);
    //        p.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
    //        p.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

    //        return await ExecuteAsync(config, storedProcedure, p, asset);
    //    }

    //    private static async Task<Response<AssetInventoryReqDto>> ExecuteAsync(IConfiguration config, string storedProcedure, DynamicParameters parameters, AssetInventoryReqDto asset)
    //    {
    //        await using var conn = new SqlConnection(config.GetConnectionString("DefaultConnection"));
    //        await conn.OpenAsync();

    //        await conn.ExecuteAsync(storedProcedure, parameters, commandType: CommandType.StoredProcedure);

    //        asset.Id = parameters.Get<int>("@Id");
    //        var status = parameters.Get<int>("@Status");
    //        var message = parameters.Get<string>("@Message");

    //        return new Response<AssetInventoryReqDto>(asset, status == 1, message);
    //    }

    //    #endregion
    //}
    public static class AssetInventoryCreator
    {
        public static async Task<Response<AssetInventoryReqDto>> CreateAsync(AssetInventoryReqDto asset, string userId, string procedure, IConfiguration config, UtilityService utilityService)
        {
            
            if (!AssetInventoryProcRegistry.Map.TryGetValue(procedure, out var binder))
                throw new InvalidOperationException($"Unsupported stored procedure: {procedure}");

            var user = await utilityService.GetUserByIdAsync(userId)
                       ?? throw new InvalidOperationException("User not found.");

            asset.CreatedBy = user.Id.ToString();

            var parameters = new DynamicParameters();
            binder(parameters, asset, user.OrganizationId.Value);

            parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
            parameters.Add("@Status", dbType: DbType.Int32, direction: ParameterDirection.Output);

            await using var conn =
                new SqlConnection(config.GetConnectionString("DefaultConnection"));

            await conn.ExecuteAsync(
                procedure,
                parameters,
                commandType: CommandType.StoredProcedure);

            asset.Id = parameters.Get<int>("@Id");

            return new Response<AssetInventoryReqDto>(
                asset,
                parameters.Get<int>("@Status") == 1,
                parameters.Get<string>("@Message"));
        }





    }
}

