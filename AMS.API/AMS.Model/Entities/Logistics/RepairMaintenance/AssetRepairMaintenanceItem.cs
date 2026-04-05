using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Logistics.RepairMaintenance
{
    public class AssetRepairMaintenanceItem
    {
        public long Id { get; set; }
        public long AssetRepairMaintenanceRequestId { get; set; }
        public long AssetInventoryId { get; set; }
        public int ProblemId { get; set; }
        public  string Status { get; set; }
        public DateTime? InspectionDate { get; set; }
        public bool IsNonRepairable { get; set; }
        public DateTime? RepairDate { get; set; }
        public decimal RepairCost { get; set; }
        public  string Part { get; set; }
        public  string Remarks { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public long? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }

        // Navigation Properties
        public AssetRepairMaintenanceRequest Request { get; set; }
    }
}
