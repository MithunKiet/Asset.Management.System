using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto
{
    public record ViewAssetInventoryDto
    {
        // Primary Identifiers
        public int? Id { get; set; }
        public string SystemCode { get; set; }
        public string SAPCode { get; set; }
        public string AdminAssetCode { get; set; }
        public string DepartmentAssetCode { get; set; }
        public string SerialNumber { get; set; }
        public int? Quantity { get; set; }
        public DateTime PurchaseDate { get; set; }
        public DateTime? EndOfLifeDate { get; set; }
        public string EndOfLifeStatus { get; set; }
        public int EndOfLifeFlag { get; set; }
        public decimal OriginalValue { get; set; }
        public int? Warranty { get; set; }
        public bool IsSerialized { get; set; }

        // Classification
        public int? AssetId { get; set; }
        public string Asset { get; set; }
        public int? TypeId { get; set; }
        public string AssetType { get; set; }
        public int? CategoryId { get; set; }
        public string AssetCategory { get; set; }
        public int? BrandId { get; set; }
        public string Brand { get; set; }
        public int? ModelId { get; set; }
        public string Model { get; set; }
        public int? AssetStatusId { get; set; }
        public string AssetStatus { get; set; }
        public int? ConditionId { get; set; }
        public string AssetCondition { get; set; }
        public int? StatusId { get; set; }
        public string Status { get; set; }

        // Configuration
        public int? AssetConfigurationId { get; set; }
        public int? ProcessorId { get; set; }
        public string Processor { get; set; }
        public int? RAMId { get; set; }
        public string RAM { get; set; }
        public int? StorageId { get; set; }
        public string Storage { get; set; }

        // Accessories
        public bool? HasDataCard { get; set; }
        public bool? HasLaptopBag { get; set; }
        public bool? HasMouse { get; set; }
        public bool? HasMonitor { get; set; }
        public bool? HasKeyboard { get; set; }
        public bool? HasCharger { get; set; }
        public bool? HasUPS { get; set; }

        // Assignment Details
        public string UsageStatus { get; set; }
        public bool IsAssigned { get; set; }
        public DateTime? AllocatedDate { get; set; }
        public int? UserAssetTransactionId { get; set; }
        public bool? HasAcknowledgement { get; set; }
        public int? LastUserId { get; set; }
        public string WorkdayId { get; set; }
        public string EmployeeCode { get; set; }
        public string LastAssignedUser { get; set; }
        public string Email { get; set; }
        public string HRPosition { get; set; }
        public string ContactNumber { get; set; }

        // Return Details
        public int? ReturnConditionId { get; set; }
        public DateTime? ReturnedDate { get; set; }
        public int? PreviouslyUserId { get; set; }
        public string PreviouslyUser { get; set; }
        public int? ReturnedToUserId { get; set; }
        public string ReturnedToUser { get; set; }

        // Stock Classification
        public int? StockCategoryId { get; set; }
        public string StockCategoryCode { get; set; }
        public string StockCategory { get; set; }

        // Location Mapping
        public int? BranchId { get; set; }
        public string Branch { get; set; }
        public int? LocationId { get; set; }
        public string Location { get; set; }
        public int RegionId { get; set; } = 0;
        public string Region { get; set; }

        // Ownership & Vendor

        // Vendor & Ownership
        public int? OwnershipId { get; set; }
        public string Ownership { get; set; }
        public int? AcquisitionTypeId { get; set; }
        public string AcquisitionType { get; set; }
        public bool IsITAsset { get; set; }
        public bool IsAMC { get; set; }
        public DateTime? AMCDate { get; set; }
        public string OwnershipCode { get; set; }
        public int? WarehouseId { get; set; }
        public string Warehouse { get; set; }
        public int? VendorId { get; set; }
        public string Vendor { get; set; }
        public string VendorSAPCode { get; set; }

        // Organizational Mapping
        public int? DepartmentId { get; set; }
        public string Department { get; set; }
        public int? OrganizationId { get; set; }
        public string Organization { get; set; }

        // Additional Info
        public string OASCode { get; set; }
        public string OASFile { get; set; }
        public string Code { get; set; }
        public int? FixSpace { get; set; }
        public string PlantCode { get; set; }
        public string Remark { get; set; }

        // Metadata
        public bool? IsActive { get; set; }
        public int? DisplayOrder { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }

    
}
