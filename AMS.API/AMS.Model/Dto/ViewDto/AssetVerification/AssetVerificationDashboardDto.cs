namespace AMS.Model.Dto.ViewDto.AssetVerification
{
    public class AssetVerificationDashboardDto
    {
        public int VerificationCycleId { get; set; }
        public string CycleCode { get; set; }
        public string Role { get; set; }
        public int TotalAssets { get; set; }
        public int PendingCount { get; set; }
        public int SubmittedCount { get; set; }
        public int ApprovedCount { get; set; }
        public int RejectedCount { get; set; }
        public int FinalApprovedCount { get; set; }
        public int FinalRejectedCount { get; set; }
    }
}
