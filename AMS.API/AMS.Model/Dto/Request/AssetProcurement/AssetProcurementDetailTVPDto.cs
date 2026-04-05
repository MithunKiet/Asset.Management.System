using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request.AssetProcurement
{
    public class AssetProcurementDetailTVPDto
    {
        public int DepartmentId { get; set; }
        public string Remarks { get; set; }
        public decimal UnitRate { get; set; }
        public int PlannedQty { get; set; }
        public string KeyNumber { get; set; }
    }
}
