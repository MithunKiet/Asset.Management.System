using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto
{
    public record AssetInventoryApprovalDto
    {
        // Header (Verification Header)
        public int? HeaderId { get; set; }
        public string ReferenceNumber { get; set; }
        public DateTime? YearMonth { get; set; }
        public int? HeaderDepartmentId { get; set; }
        public int? VerifiedByUserId { get; set; }
        public string HeaderStatus { get; set; }

        // Detail (Verification Details)
        public int? VerificationHeaderId { get; set; }
        public int? AssetInventoryIdFromDetail { get; set; }
        public int? VerifiedConditionId { get; set; }
        public string VerificationRemarks { get; set; }


        // Asset (Inventories Master)
        public int? OwnershipId { get; set; }
        public string Ownership { get; set; }
        public string OwnershipCode { get; set; }
        public int? AcquisitionTypeId { get; set; }
        public string AcquisitionType { get; set; }
        public int AssetInventoryId { get; set; }
        public int AssetId { get; set; }
        public string Asset { get; set; }
        public int? BrandId { get; set; }
        public string Brand { get; set; }
        public int? ModelId { get; set; }
        public string Model { get; set; }
        public string SAPCode { get; set; }
        public string SerialNumber { get; set; }
        public int? BranchId { get; set; }
        public string Branch { get; set; }
        public int? LocationId { get; set; }
        public string Location { get; set; }
        public int? RegionId { get; set; }
        public string Region { get; set; }
        public int? WarehouseId { get; set; }
        public string Warehouse { get; set; }
        public int? VendorId { get; set; }
        public string Vendor { get; set; }
        public int? AssetConditionId { get; set; }
        public string AssetCondition { get; set; }
        public string Remarks { get; set; }
        
    }
}
