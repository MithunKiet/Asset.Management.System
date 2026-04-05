using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Pagging
{
    public class AssetProcurementParam: PaginationParams
    {
        public string Organization { get; set; }
        public string RequirementCode { get; set; }
        public string FinancialYear { get; set; }
        public string Asset { get; set; }
        public string OASCode { get; set; }
        public string PurchaseOrderNumber { get; set; }
        public int TotalPlannedQty { get; set; }
        public decimal TotalPlannedAmount { get; set; }
        public string Department { get; set; }
        public string Remarks { get; set; }
        public decimal UnitRate { get; set; }
        public int PlannedQty { get; set; }
        public int AllocatedQty { get; set; }
        public int BalanceQty { get; set; }
        public decimal Amount { get; set; }
        public string KeyNumber { get; set; }
    }
}
