using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Asset
{
    public class AssetProcurementAggregateDto
    {
        public AssetProcurementHeaderDto Header { get; set; } = default!;
        public List<AssetProcurementDetailDto> Details { get; set; } = [];
    }

}
