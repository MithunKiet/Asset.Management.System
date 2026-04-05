using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Views.Asset
{
    public class AssetProcurementDetailView
    {
        public int Id { get; set; }
        public int AssetProcurementHeaderId { get; set; }

        public int OrganizationId { get; set; }
        public string Organization { get; set; }

        public string RequirementCode { get; set; }
        public DateTime RequestDate { get; set; }
        public string OASCode { get; set; }
        public string PurchaseOrderNumber { get; set; }
        public string FinancialYear { get; set; }
        public int DepartmentId { get; set; }
        public string Department { get; set; }

        public int AssetMasterId { get; set; }
        public string Asset { get; set; }

        public int TotalPlannedQty { get; set; }
        public decimal TotalPlannedAmount { get; set; }

        
        public string Remarks { get; set; }
        public decimal UnitRate { get; set; }
        public int PlannedQty { get; set; }
        public int AllocatedQty { get; set; }
        public int BalanceQty { get; set; }
        public decimal Amount { get; set; }
        public string KeyNumber { get; set; }

        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }

        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }

        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
