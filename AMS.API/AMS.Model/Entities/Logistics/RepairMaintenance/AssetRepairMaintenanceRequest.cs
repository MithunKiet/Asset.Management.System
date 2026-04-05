using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Logistics.RepairMaintenance
{
    public class AssetRepairMaintenanceRequest
    {
        public long Id { get; set; }
        public string RequestNumber { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; }
        public string? Status { get; set; }
        public bool IsActive { get; set; }
        public int DepartmentId { get; set; }
        public int OrganizationId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public long? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }

        // Navigation Property
        public ICollection<AssetRepairMaintenanceItem> Items { get; set; } = new List<AssetRepairMaintenanceItem>();
    }

}
