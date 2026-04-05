using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request.AssetProcurement
{
    public record AssetProcurementRequestDto
    {
        public int HeaderId { get; set; } = 0;
        public string FinancialYear { get; set; }
        public int AssetMasterId { get; set; }
        public string OASCode { get; set; }
        public string PurchaseOrder { get; set; }
        public List<AssetProcurementDetailTVPDto> Details  { get; set; }
    }
}
