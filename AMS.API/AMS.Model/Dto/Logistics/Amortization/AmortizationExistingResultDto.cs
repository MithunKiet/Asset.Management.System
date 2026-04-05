using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Amortization
{
    public class AmortizationExistingResultDto
    {
        public long AssetId { get; set; }
        public string Asset { get; set; }
        public string Type { get; set; }
        public string Category { get; set; }
        public string AssetCategory { get; set; }

        public string Status { get; set; }
        public int ApprovalStageId { get; set; }
        public bool IsActive { get; set; }

        public string RequestNumber { get; set; }
        public DateTime RequestDate { get; set; }

        public string Department { get; set; }
        public string Organization { get; set; }
        public string Warehouse { get; set; }
    }
}

