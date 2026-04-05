using AMS.Model.Enums;
using System.ComponentModel.DataAnnotations;

namespace AMS.Model.Dto.Request.AssetVerification
{
    public class SubmitAssetVerificationRequest
    {
        [Required]
        public int VerificationCycleId { get; set; }

        [Required]
        public List<SubmitAssetVerificationItemRequest> Items { get; set; } = new();
    }

    public class SubmitAssetVerificationItemRequest
    {
        [Required]
        public int AssetInventoryId { get; set; }

        [Required]
        public AssetVerificationStatus VerificationStatus { get; set; }

        [MaxLength(1000)]
        public string Remarks { get; set; }

        [MaxLength(500)]
        public string DamageImagePath { get; set; }
    }
}
