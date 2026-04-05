using AMS.Model.Enums;

namespace AMS.Model.Entities.AssetVerification
{
    public class ApprovalLog
    {
        public int Id { get; set; }
        public int VerificationCycleId { get; set; }
        public int? AssetVerificationRecordId { get; set; }
        public int ActionByUserId { get; set; }
        public string ActionByRole { get; set; }
        public AssetVerificationDecisionStatus ActionStatus { get; set; }
        public string Comments { get; set; }
        public DateTime ActionAt { get; set; } = DateTime.UtcNow;
        public string MetadataJson { get; set; }
    }
}
