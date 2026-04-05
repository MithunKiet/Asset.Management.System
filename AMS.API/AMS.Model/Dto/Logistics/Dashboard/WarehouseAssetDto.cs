using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Dashboard
{
    public record WarehouseAssetDto
    {
        public string Asset { get; set; }
        public string Warehouse { get; set; }   // NULL → empty string bhi ho sakta hai
        public int AssetCount { get; set; }
    }
}
