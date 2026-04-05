using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Dashboard
{
    public record AssetDashboardRequestDto
    {
        public int WarehouseId { get; set; } = 0;
    }
}
