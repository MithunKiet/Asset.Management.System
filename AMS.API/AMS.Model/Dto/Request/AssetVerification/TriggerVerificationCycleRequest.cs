using System.ComponentModel.DataAnnotations;

namespace AMS.Model.Dto.Request.AssetVerification
{
    public class TriggerVerificationCycleRequest
    {
        [Required]
        public string CycleMonth { get; set; }

        public DateTime? OpenDate { get; set; }
        public int? VerificationWindowDays { get; set; }
        public string Remarks { get; set; }
    }
}
