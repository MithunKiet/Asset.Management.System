using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AMS.Model.Dto.MasterDto
{
    public record ModelMasterDto
    {
        public int Id { get; set; }
        public string Model { get; set; } = string.Empty;
        public int AssetId { get; set; }
        public int BrandId { get; set; }
        [JsonIgnore] public int? CreatedBy { get; set; }
    }
}
