using System.Text.Json.Serialization;

namespace AMS.Model.Dto.MasterDto
{
    public record OrganizationMasterDto
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }

        [JsonIgnore] public bool IsActive { get; set; }
        [JsonIgnore] public int DisplayOrder { get; set; }
        [JsonIgnore] public int? CreatedBy { get; set; }
         
        [JsonIgnore] public DateTime? UpdatedDate { get; set; }
    }
}
