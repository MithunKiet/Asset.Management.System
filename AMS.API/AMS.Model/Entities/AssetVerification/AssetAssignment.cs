namespace AMS.Model.Entities.AssetVerification
{
    public class AssetAssignment
    {
        public int Id { get; set; }
        public int AssetInventoryId { get; set; }
        public int BCMUserId { get; set; }
        public int BMUserId { get; set; }
        public int BranchId { get; set; }
        public int? RegionId { get; set; }
        public int? LocationId { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
