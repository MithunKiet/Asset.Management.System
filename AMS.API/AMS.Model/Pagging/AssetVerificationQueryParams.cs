namespace AMS.Model.Pagging
{
    public class AssetVerificationQueryParams : PaginationParams
    {
        public int VerificationCycleId { get; set; }
        public int? UserId { get; set; }
        public string Status { get; set; }
        public string SearchText { get; set; }
    }
}
