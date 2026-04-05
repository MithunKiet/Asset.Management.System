using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Asset
{
    public class AssetProcurementSummaryDto
    {
        public int ProcurementYear { get; set; }
        public string Asset { get; set; }
        public int ProcuredQuantity { get; set; }      // Planned
        public int PurchaseQuantity { get; set; }       // Actual Purchase
        public int AssignedQuantity { get; set; }
        public int UnassignedQuantity { get; set; }
    }
}
