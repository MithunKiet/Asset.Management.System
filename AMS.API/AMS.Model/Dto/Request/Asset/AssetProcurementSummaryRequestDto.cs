using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request.Asset
{
    public record AssetProcurementSummaryRequestDto
    {
        public int DepartmentId { get; set; }
        public int? FromYear { get; set; }
        public int? ToYear { get; set; }
    }
}
