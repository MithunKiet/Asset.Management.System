using AMS.Model.Enums;

namespace AMS.Model.Entities.AssetVerification
{
    public class VerificationNotification
    {
        public int Id { get; set; }
        public int VerificationCycleId { get; set; }
        public int RecipientUserId { get; set; }
        public AssetVerificationNotificationType NotificationType { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public bool IsSent { get; set; } = false;
        public DateTime? SentAt { get; set; }
        public string Channel { get; set; } = "Email";
        public string FailureReason { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
