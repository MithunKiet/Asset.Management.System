using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto
{
    public class SoftwareMasterDto
    {
        public int Id { get; set; }
        public string SoftwareName { get; set; } = string.Empty;
        //public string SoftwareCode { get; set; } = string.Empty;
        public decimal Version { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;

        public bool IsDeleted { get; set; } = false;
        [JsonIgnore] public bool IsActive { get; set; } = true;
        [JsonIgnore] public int DisplayOrder { get; set; } = 0;
        [JsonIgnore] public int? CreatedBy { get; set; }


    }
}
