using System.Text.Json.Serialization;

namespace AMS.Model.Dto.MasterDto
{
    public record RegionMasterDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        [JsonIgnore] public bool IsActive { get; set; }
        [JsonIgnore] public int DisplayOrder { get; set; }
        [JsonIgnore] public int? CreatedBy { get; set; }
         
    }
}
