using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto
{
    public record ModelDto
    {
        public int Id { get; set; }
        public string Model { get; set; } = string.Empty;
        public int AssetId { get; set; }
        public string AssetName { get; set; }
        public int BrandId { get; set; }
        public string BrandName { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        [JsonIgnore] public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
