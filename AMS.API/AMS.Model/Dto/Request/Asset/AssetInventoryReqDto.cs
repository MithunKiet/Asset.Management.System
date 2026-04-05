using AMS.Model.Enums;
using AMS.Model.Enums.Validator;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request.Asset
{
    [DebuggerDisplay("Id={Id}, Serial={SerialNumber}, SAP={SAPCode}, AdminCode={AdminAssetCode}")]
    //[DebuggerDisplay("{DebuggerDisplay,nq}")]

    public record AssetInventoryReqDto
    {
        public int Id { get; set; }
        public int BrandId { get; set; }
        public int AssetId { get; set; }
        public int ModelId { get; set; }
        public string SAPCode { get; set; }
        public string AdminAssetCode { get; set; }
        public string DepartmentAssetCode { get; set; }
        public bool IsSerialized { get; set; }
        public string SerialNumber { get; set; }
        public string PurchaseDate { get; set; }

        [Column(TypeName = "date")]
        public string EndOfLifeDate { get; set; }
        public decimal OriginalValue { get; set; }
        public int Warranty { get; set; }
        public int BranchId { get; set; }
        public int LocationId { get; set; }
        public int DepartmentId { get; set; }
        public int OrganizationId { get; set; }

        [ValidEnum(typeof(OwnershipType))]
        public OwnershipType OwnershipId { get; set; } = OwnershipType.HaierIndiaLimited;

        [ValidEnum(typeof(AcquisitionType))]
        public AcquisitionType AcquisitionTypeId { get; set; } = AcquisitionType.Asset;

        public int? WarehouseId { get; set; } = 0;
        public int? RegionId { get; set; } = 0;
        public int? VendorId { get; set; } = 0;
        public string OasCode { get; set; }
        public int ConditionId { get; set; } = 1;
        [Column(TypeName = "date")]
        public string DisposedDate { get; set; }
        public int AssetStatusId { get; set; } = 6;
        public int Quantity { get; set; } = 0;
        public bool IsAMC { get; set; } = false;
        public string AMCDate { get; set; }
        public string Remarks { get; set; }
        [JsonIgnore]
        public string CreatedBy { get; set; }
    }
}
