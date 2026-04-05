using System.Text.Json.Serialization;

namespace AMS.Model.Dto.ViewDto
{
    public record DivisionDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; } = 0;
        [JsonIgnore] public int? CreatedBy { get; set; }
        [JsonIgnore] public DateTime CreatedDate { get; set; } = DateTime.Now;


    }
}
