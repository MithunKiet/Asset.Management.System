using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AMS.Model.Pagging
{
    public class AssetInventoryParams : PaginationParams
    {
        public string OwnershipCode { get; set; } = string.Empty;
        public string Ownership { get; set; } = string.Empty;
        public string AcquisitionType { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string Warehouse { get; set; } = string.Empty;
        public string Vendor { get; set; } = string.Empty;
        public string SystemCode { get; set; } = string.Empty;
        public string SAPCode { get; set; } = string.Empty;
        public string AdminAssetCode { get; set; } = string.Empty;
        public string DepartmentAssetCode { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string UsageStatus { get; set; } = string.Empty;
        public string OASCode { get; set; } = string.Empty;
        public string OASFile { get; set; } = string.Empty;
        public string Asset { get; set; } = string.Empty;
        public string AssetType { get; set; } = string.Empty;
        public string AssetStatus { get; set; } = string.Empty;
        public string Processor { get; set; }
        public string RAM { get; set; }
        public string Storage { get; set; }
        public string AssetCategory { get; set; } = string.Empty;
        public string WorkdayId { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public string LastAssignedUser { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string Branch { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Organization { get; set; } = string.Empty;
        public string Remark { get; set; } = string.Empty;
        public string Remark0 { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string AssetCondition { get; set; } = string.Empty;


        // Newly Added Fields
        public string Email { get; set; } = string.Empty;
        public string HRPosition { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public string PreviouslyUser { get; set; } = string.Empty;

        // Nullable Date Fields
        public DateTime? AllocatedDate { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? CreatedDate { get; set; }

        // Numeric Fields
        public decimal? OriginalValue { get; set; }
        public int? Warranty { get; set; }

        // Boolean Field
        public bool? IsDisposedOnly { get; set; }
        public bool? IsEndOfLifeOnly { get; set; }
        public bool? IsActive { get; set; }
    }
}
