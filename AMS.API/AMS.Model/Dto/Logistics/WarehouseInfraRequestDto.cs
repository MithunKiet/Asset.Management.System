using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics
{
    public record WarehouseInfraRequestDto
    {
        public long Id { get; set; }
        public int RegionId { get; set; }
        public int WarehouseId { get; set; }
        public int AssetId { get; set; }
        public int Quantity { get; set; }
    }
}
