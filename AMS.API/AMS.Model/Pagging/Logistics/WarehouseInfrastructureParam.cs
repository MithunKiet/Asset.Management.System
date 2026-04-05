using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Pagging.Logistics
{
    public class WarehouseInfrastructureParam : PaginationParams
    {
        public string Region { get; set; }
        public string Warehouse { get; set; }
        public string WarehouseCode { get; set; }
        public string WarehouseClass { get; set; }
        public int FixSpace { get; set; }
        public string AssetName { get; set; }

    }
}
