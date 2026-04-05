using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Dashboard.Logistics
{
    public class BLMDashboardDto
    {
        public List<StatusSummaryDto> RequestStatus { get; set; }
        public List<StatusSummaryDto> ItemStatus { get; set; }
        public List<AssetStatusSummaryDto> AssetSummary { get; set; }
    }
}
