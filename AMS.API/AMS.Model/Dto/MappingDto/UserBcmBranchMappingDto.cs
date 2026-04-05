namespace AMS.Model.Dto.MappingDto
{
    public class UserBcmBranchMappingDto
    {
        public int UserId { get; set; }
        public List<int> BranchIds { get; set; } = new();
    }
}
