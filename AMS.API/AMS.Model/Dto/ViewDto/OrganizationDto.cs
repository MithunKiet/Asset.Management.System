using System.Text.Json.Serialization;

namespace AMS.Model.Dto.ViewDto
{
    public record OrganizationDto
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
         
    }
}
