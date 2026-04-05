using System.Text.Json.Serialization;

namespace AMS.Model.Dto.MasterDto
{
    public record BranchMasterDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public int RegionId { get; set; }
        public int StateId { get; set; }
        [JsonIgnore] public bool IsActive { get; set; } = true;
        [JsonIgnore] public int DisplayOrder { get; set; } = 0;
        [JsonIgnore] public int? CreatedBy { get; set; }
         

    }
}
