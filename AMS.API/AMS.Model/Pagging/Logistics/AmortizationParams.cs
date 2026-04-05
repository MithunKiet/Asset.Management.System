using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Pagging.Logistics
{
    public class AmortizationParams : PaginationParams
    {
        public string RequestNumber { get; set; }
        public DateTime RequestDate { get; set; }
        public string HeaderStatus { get; set; }
        public string Department { get; set; }
        public string Organization { get; set; }
        public string Warehouse { get; set; }

        public string Asset { get; set; }
        public string AssetCodePrefix { get; set; }
        public string Type { get; set; }
        public string Category { get; set; }
        public string AssetCategory { get; set; }

        public string PurchaseType { get; set; }   // Amortized / Direct Purchase

        public int Quantity { get; set; }

        public bool HasQuotationDocuments { get; set; }
        public bool HasPurchaseOrderDocuments { get; set; }
        public bool IsMovedToInventory { get; set; }

        public string Remarks { get; set; }

        public string Status { get; set; }

        public string ApproverName { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string ApproverRemarks { get; set; }

        public string OASCode { get; set; }
        public string Vendor { get; set; }
        public string VendorSAPCode { get; set; }

        public decimal? Amount { get; set; }
        public int? Installment { get; set; }

        public string WorkdayId { get; set; }
        public string CreatedName { get; set; }

    }
}
