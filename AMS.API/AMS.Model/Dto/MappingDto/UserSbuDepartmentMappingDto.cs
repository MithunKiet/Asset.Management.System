namespace AMS.Model.Dto.MappingDto
{
    public class UserSbuDepartmentMappingDto
    {
        public int UserId { get; set; }
        public List<int> DepartmentIds { get; set; } = new();
    }
}
