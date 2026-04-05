using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.RepairMaintenance
{
    public class UpdateRepairStatusDto
    {
        [Required(ErrorMessage = "Asset Repair Maintenance Item Id is required.")]
        public int AssetRepairMaintenanceItemId { get; set; } 
        public string Status { get; set; } = string.Empty;
        public DateTime? InspectionDate { get; set; }
        public bool IsNonRepairable { get; set; }
        public DateTime? RepairDate { get; set; }
        public decimal? RepairCost { get; set; }
        public string Part { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
    }
}
