using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Asset
{
    public record AcknowledgedAssetQueryDto
    {
        public int DepartmentId { get; set; } = 0;
        public int StatusId { get; set; } = 0;
        public string SearchText { get; set; } = string.Empty;
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
