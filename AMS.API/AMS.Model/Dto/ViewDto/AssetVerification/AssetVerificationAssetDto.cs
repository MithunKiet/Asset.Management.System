using AMS.Model.Enums;

namespace AMS.Model.Dto.ViewDto.AssetVerification
{
    public class AssetVerificationAssetDto
    {
        public int AssetInventoryId { get; set; }
        public int VerificationCycleId { get; set; }
        public string DepartmentAssetCode { get; set; }
        public string AssetName { get; set; }
        public string SerialNumber { get; set; }
        public string BranchName { get; set; }
        public string LocationName { get; set; }
        public AssetVerificationStatus VerificationStatus { get; set; }
        public string DecisionStatus { get; set; }
        public string Remarks { get; set; }
        public string DamageImagePath { get; set; }
        public DateTime? BCMSubmittedAt { get; set; }
        public DateTime? BMActionAt { get; set; }
    }
}
