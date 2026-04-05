using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Asset
{
    public class AssetProcurementHeaderDto
    {
        public int Id { get; set; }
        public string RequirementCode { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; }
        public string PurchaseOrderNumberUpper { get; set; } = string.Empty;
        public string OASCodeUpper { get; set; } = string.Empty;
        public int OrganizationId { get; set; }
        public string FinancialYear { get; set; } = string.Empty;
        public int AssetMasterId { get; set; }
        public string OASCode { get; set; } = string.Empty;
        public string PurchaseOrderNumber { get; set; } = string.Empty;
        public int TotalPlannedQty { get; set; }
        public decimal TotalPlannedAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
