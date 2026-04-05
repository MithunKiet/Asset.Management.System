using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AMS.Model.Dto.MasterDto
{
    public class WareHouseRequestDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string PlantCode { get; set; } = string.Empty;
        public int FixSpace { get; set; }
        public int RegionId { get; set; }
        public string ? Class { get; set; }
    }
}
