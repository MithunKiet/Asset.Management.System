using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AMS.Model.Dto.MasterDto
{
    public record AssetMasterDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string AssetCodePrefix { get; set; } = string.Empty;
        public int TypeId { get; set; }
        public int CategoryId { get; set; }
        public int AssetCategoryId { get; set; }
        public int MasterCategoryId { get; set; }
        public int OrganizationId { get; set; }
        public int DepartmentId { get; set; }
        [JsonIgnore] public bool IsActive { get; set; } = true;
        [JsonIgnore] public int DisplayOrder { get; set; } = 0;
        [JsonIgnore] public int? CreatedBy { get; set; }

    }
}
