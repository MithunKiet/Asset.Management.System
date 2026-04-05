using AMS.Model.Enums;

namespace AMS.Model.Entities.AssetVerification
{
    public class VerificationCycle
    {
        public int Id { get; set; }
        public string CycleCode { get; set; }
        public DateTime CycleMonth { get; set; }
        public DateTime OpenDate { get; set; }
        public DateTime DueDate { get; set; }
        public int VerificationWindowDays { get; set; }
        public AssetVerificationCycleStatus Status { get; set; } = AssetVerificationCycleStatus.Draft;
        public int TriggeredByUserId { get; set; }
        public DateTime TriggeredAt { get; set; } = DateTime.UtcNow;
        public int? FinalizedByUserId { get; set; }
        public DateTime? FinalizedAt { get; set; }
        public string Remarks { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public ICollection<AssetVerificationRecord> Verifications { get; set; } = new List<AssetVerificationRecord>();
    }
}
