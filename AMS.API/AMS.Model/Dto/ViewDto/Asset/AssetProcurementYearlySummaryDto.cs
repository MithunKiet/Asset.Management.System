using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto.Asset
{
    public class AssetProcurementYearlySummaryDto
    {
        public int AssetId { get; set; }
        public string AssetName { get; set; }
        public int FinancialYear { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int PlannedQty { get; set; }
        public int BalanceQty { get; set; }
        public int AllocatedQty { get; set; }
    }
}
