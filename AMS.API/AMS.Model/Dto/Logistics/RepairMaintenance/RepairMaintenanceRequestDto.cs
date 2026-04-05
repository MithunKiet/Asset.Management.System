using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.RepairMaintenance
{
    public class RepairMaintenanceRequestDto
    {
        public int Id { get; set; }
        public int AssetInventoryId { get; set; }
        public int ProblemId { get; set; }
        public decimal RepairCost { get; set; }
        public string Remarks { get; set; }
    }
}
