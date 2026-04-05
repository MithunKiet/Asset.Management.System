using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.RepairMaintenance
{
    public class ViewAssetRepairMaintenanceItemDto
    {
        public int Id { get; set; }
        public int AssetRepairMaintenanceRequestId { get; set; }

        public string RequestNumber { get; set; }
        public DateTime RequestDate { get; set; }

        public string RequesterName { get; set; }
        public string RequesterWorkdayId { get; set; }
        public string WarehouseName { get; set; }

        public int AssetInventoryId { get; set; }
        public string Asset { get; set; }
        public string AcquisitionType { get; set; }
        public string SerialNumber { get; set; }
        public string Branch { get; set; }
        public string Model { get; set; }

        public int ProblemId { get; set; }
        public string Problem { get; set; }

        public string Status { get; set; }

        public DateTime? InspectionDate { get; set; }
        public bool IsNonRepairable { get; set; }

        public DateTime? RepairDate { get; set; }
        public decimal RepairCost { get; set; }

        public string Part { get; set; }
        public string Remarks { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
