using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Dashboard
{
    public record OwnershipAssetDto
    {
        public string OwnershipCode { get; set; }
        public int AssetCount { get; set; }
    }
}
