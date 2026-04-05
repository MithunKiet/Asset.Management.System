using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Dashboard
{
    public record AssetDashboardResponseDto
    {
        public List<OwnershipAssetDto> OwnershipAssets { get; set; }
        public List<TotalAssetDto> TotalAssets { get; set; }
        public List<WarehouseAssetDto> WarehouseAssets { get; set; }
    }
}
