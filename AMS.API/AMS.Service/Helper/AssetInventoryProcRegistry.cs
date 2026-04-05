using AMS.Model.Dto.Request.Asset;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.Helper
{
    public static class AssetInventoryProcRegistry
    {
        public const string IT = "SP_ManageAssetInventoryIT";
        public const string HR = "SP_ManageAssetInventoryHR";
        public const string Logistics = "SP_ManageAssetInventoryLogistics";

        public static readonly IReadOnlyDictionary<string, Action<DynamicParameters, AssetInventoryReqDto, int>> Map
            = new Dictionary<string, Action<DynamicParameters, AssetInventoryReqDto, int>>
            {
                [IT] = (p, a, orgId) =>
                {
                    AddCommon(p, a, orgId);
                    AddDisposedDate(p, a); 
                },

                [HR] = (p, a, orgId) =>
                {
                    AddCommon(p, a, orgId);
                    AddQuantity(p, a);
                    AddAMC(p, a);
                },

                [Logistics] = (p, a, orgId) =>
                {
                    AddCommon(p, a, orgId);
                    AddQuantity(p, a);
                    AddAMC(p, a);
                    AddSerialization(p, a);
                }
            };

        private static void AddCommon(DynamicParameters p, AssetInventoryReqDto a, int orgId)
        {
            p.Add("@Id", a.Id, DbType.Int32, ParameterDirection.InputOutput);
            p.Add("@SAPCode", a.SAPCode);
            p.Add("@AdminAssetCode", a.AdminAssetCode);
            p.Add("@SerialNumber", a.SerialNumber);
            p.Add("@PurchaseDate", a.PurchaseDate);
            p.Add("@EndOfLifeDate", a.EndOfLifeDate);
            p.Add("@OriginalValue", a.OriginalValue);
            p.Add("@Warranty", a.Warranty);
            p.Add("@OASCode", a.OasCode);
            p.Add("@ConditionId", a.ConditionId);
            p.Add("@AssetId", a.AssetId);
            p.Add("@BrandId", a.BrandId);
            p.Add("@ModelId", a.ModelId);
            p.Add("@BranchId", a.BranchId);
            p.Add("@LocationId", a.LocationId);
            p.Add("@OwnershipId", a.OwnershipId);
            p.Add("@AcquisitionTypeId", a.AcquisitionTypeId);
            p.Add("@RegionId", a.RegionId);
            p.Add("@WarehouseId", a.WarehouseId);
            p.Add("@VendorId", a.VendorId);
            p.Add("@DepartmentId", a.DepartmentId);
            p.Add("@OrganizationId", orgId);
            p.Add("@AssetStatusId", a.AssetStatusId);
            p.Add("@Remark", a.Remarks);
            p.Add("@CreatedBy", a.CreatedBy);
        }

        private static void AddQuantity(DynamicParameters p, AssetInventoryReqDto a)
            => p.Add("@Quantity", a.Quantity);

        private static void AddAMC(DynamicParameters p, AssetInventoryReqDto a)
        {
            p.Add("@IsAMC", a.IsAMC);
            p.Add("@AMCDate", a.AMCDate);
        }

        private static void AddSerialization(DynamicParameters p, AssetInventoryReqDto a)
            => p.Add("@IsSerialized", a.IsSerialized);

        private static void AddDisposedDate(DynamicParameters p, AssetInventoryReqDto a)
            => p.Add("@DisposedDate", a.DisposedDate);
    }
}
