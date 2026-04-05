using System.ComponentModel.DataAnnotations;

namespace AMS.Model.Dto.Request.AssetVerification
{
    public class ReviewVerificationRequest
    {
        [Required]
        public int VerificationCycleId { get; set; }

        [Required]
        public bool IsApproved { get; set; }

        [MaxLength(1000)]
        public string Comments { get; set; }

        public List<int> AssetInventoryIds { get; set; } = new();
    }
}
