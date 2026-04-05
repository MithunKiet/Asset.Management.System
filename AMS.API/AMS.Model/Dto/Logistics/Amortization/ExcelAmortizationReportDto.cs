using AMS.Model.Entities.Logistics.Amortization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Amortization
{
    public record ExcelAmortizationReportDto
    {
        public long Id { get; set; }
        public string RequestNumber { get; set; }
        public DateTime RequestDate { get; set; }
        public string PurchaseType { get; set; }
        public bool HasQuotationDocuments { get; set; }
        public bool HasPurchaseOrderDocuments { get; set; }
        public bool IsMovedToInventory { get; set; }
        public string Status { get; set; }
        public string Asset { get; set; }
        public string Type { get; set; }
        public int Quantity { get; set; }
        public string Remarks { get; set; }
        public string Organization { get; set; }
        public string Department { get; set; }
        public string Warehouse { get; set; }
        public string ApproverName { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string ApproverRemarks { get; set; }
        public string OASCode { get; set; }
        public string Vendor { get; set; }
        public decimal? Amount { get; set; }
        public int? Installment { get; set; }
        public string WorkdayId { get; set; }
        public string CreatedName { get; set; }
        public List<AssetAmortizationInstallment> AssetAmortizationInstallments { get; set; }


    }
}
