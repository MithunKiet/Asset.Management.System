using System.Text.Json.Serialization;

namespace AMS.Model.Dto.ViewDto
{
    public record BranchDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public int RegionId { get; set; }
        public string Region { get; set; }
        public int StateId { get; set; }
        public string State { get; set; }
        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; } = 0;
        [JsonIgnore] public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }


    }
}
