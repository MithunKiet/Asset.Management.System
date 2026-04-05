using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Dashboard
{
    public record TotalAssetDto
    {
        public string Asset { get; set; }
        public int AssetCount { get; set; }
    }
}
