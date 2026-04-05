using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.RepairMaintenance
{
    public class RepairMaintenanceDto
    {
        public ViewRepairMaintenanceRequestDto RepairMaintenanceRequest { get; set; }
        public List<ViewAssetRepairMaintenanceItemDto> RepairMaintenanceItems { get; set; }
    }

}
