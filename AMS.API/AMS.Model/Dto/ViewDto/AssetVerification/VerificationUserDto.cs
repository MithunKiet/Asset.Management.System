namespace AMS.Model.Dto.ViewDto.AssetVerification
{
    public class VerificationUserDto
    {
        public int UserId { get; set; }
        public string OfficialEmail { get; set; }
        public string Role { get; set; }
        public int? DepartmentId { get; set; }
        public int? LocationId { get; set; }
        public int? BranchId { get; set; }
    }
}
