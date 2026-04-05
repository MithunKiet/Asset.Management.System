 

namespace AMS.Model.Dto.Request.Asset.logistics
{
    public class RepairMaintenanceAssetInventoryDto
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string Category { get; set; }
        public int? OwnershipId { get; set; }
        public string Ownership { get; set; }
        public string OwnershipCode { get; set; }
        public int AssetId { get; set; }
        public string Asset { get; set; }
        public int? BrandId { get; set; }
        public string Brand { get; set; }
        public int? ModelId { get; set; }
        public string Model { get; set; }
        public int? BranchId { get; set; }
        public string Branch { get; set; }
        public int? LocationId { get; set; }
        public string Location { get; set; }
        public int? DepartmentId { get; set; }
        public string Department { get; set; }
        public int? OrganizationId { get; set; }
        public string Organization { get; set; }
        public int? RegionId { get; set; }
        public string Region { get; set; }
        public int? WarehouseId { get; set; }
        public string Warehouse { get; set; }
        public int? AcquisitionTypeId { get; set; }
        public string AcquisitionType { get; set; }
        public string SystemCode { get; set; }
        public string SAPCode { get; set; }
        public string AdminAssetCode { get; set; }
        public string DepartmentAssetCode { get; set; }
        public string SerialNumber { get; set; }
        public int Quantity { get; set; }
        public int ProblemId { get; set; } = 0;
        public string CurrentStatus { get; set; }
        public DateTime? RepairDate { get; set; }
        public decimal? RepairCost { get; set; }
        public string Part { get; set; }
        public string Remarks { get; set; }

    }
}
