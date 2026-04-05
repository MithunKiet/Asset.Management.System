using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Masters
{
    public class WarehouseInfrastructureMaster
    {
        public int OrganizationId { get; set; }
        public int WarehouseId { get; set; }
        public int AssetMasterId { get; set; }
        public int Quantity { get; set; }
        public bool IsActive { get; set; } = true;
        public long? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; } = false;
        public long? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
