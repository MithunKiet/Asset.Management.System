using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Dashboard.Logistics
{
    public class AssetStatusSummaryDto
    {
        public string Asset { get; set; }
        public string Status { get; set; }
        public int TotalCount { get; set; }
    }
}
