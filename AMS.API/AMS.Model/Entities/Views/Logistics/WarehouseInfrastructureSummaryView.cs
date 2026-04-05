using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Views.Logistics
{
    public class WarehouseInfrastructureSummaryView
    {
        public long Id { get; set; }
        public int OrganizationId { get; set; }
        public int RegionId { get; set; }
        public string Region { get; set; }

        public int WarehouseId { get; set; }
        public string Warehouse { get; set; }
        public string WarehouseCode { get; set; }

        public int FixSpace { get; set; }
        public string WarehouseClass { get; set; }

        public int AssetMasterId { get; set; }
        public string AssetName { get; set; }
        public string AssetCode { get; set; }
        public string AssetCodePrefix { get; set; }
        public string AdminCode { get; set; }

        public int Quantity { get; set; }
        public int CurrentInventoryQty { get; set; }

        public bool IsActive { get; set; }

        public long? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }

        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public bool IsDeleted { get; set; }

        public long? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
