using AMS.Model.Enums;

namespace AMS.Model.Entities.AssetVerification
{
    public class AssetVerificationRecord
    {
        public int Id { get; set; }
        public int VerificationCycleId { get; set; }
        public int AssetInventoryId { get; set; }
        public int? SBUUserId { get; set; }
        public int BMUserId { get; set; }
        public int BCMUserId { get; set; }
        public AssetVerificationStatus VerificationStatus { get; set; } = AssetVerificationStatus.Pending;
        public AssetVerificationDecisionStatus DecisionStatus { get; set; } = AssetVerificationDecisionStatus.Pending;
        public string Remarks { get; set; }
        public string DamageImagePath { get; set; }
        public DateTime? BCMSubmittedAt { get; set; }
        public DateTime? BMActionAt { get; set; }
        public string BMComments { get; set; }
        public DateTime? FinalActionAt { get; set; }
        public string FinalComments { get; set; }
        public bool IsDeleted { get; set; } = false;
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public VerificationCycle VerificationCycle { get; set; }
    }
}
