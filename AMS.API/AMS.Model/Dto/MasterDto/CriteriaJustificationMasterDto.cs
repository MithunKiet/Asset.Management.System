using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AMS.Model.Dto.MasterDto
{
    public record CriteriaJustificationMasterDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; } = true;
        [JsonIgnore] public int DisplayOrder { get; set; } = 0;
        [JsonIgnore] public int? CreatedBy { get; set; }
        [JsonIgnore] public DateTime CreatedDate { get; set; } = DateTime.Now;

    }
}
