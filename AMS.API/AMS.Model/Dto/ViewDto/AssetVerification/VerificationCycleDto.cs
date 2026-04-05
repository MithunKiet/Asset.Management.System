using AMS.Model.Enums;

namespace AMS.Model.Dto.ViewDto.AssetVerification
{
    public class VerificationCycleDto
    {
        public int Id { get; set; }
        public string CycleCode { get; set; }
        public DateTime CycleMonth { get; set; }
        public DateTime OpenDate { get; set; }
        public DateTime DueDate { get; set; }
        public AssetVerificationCycleStatus Status { get; set; }
        public string Remarks { get; set; }
    }
}
