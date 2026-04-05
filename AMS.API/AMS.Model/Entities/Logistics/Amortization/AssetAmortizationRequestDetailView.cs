using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Logistics.Amortization
{
    public class AssetAmortizationRequestDetailView
    {
        public long Id { get; set; }
        public long HeaderId { get; set; }
        public bool IsAmortized { get; set; }
        public string PurchaseType { get; set; }
        public int AssetId { get; set; }
        public int Quantity { get; set; }
        public bool HasQuotationDocuments { get; set; }
        public bool HasPurchaseOrderDocuments { get; set; }
        public bool IsMovedToInventory { get; set; }
        public string Asset { get; set; }
        public string AssetCodePrefix { get; set; }

        public string Type { get; set; }
        public string Category { get; set; }
        public int CategoryId { get; set; }

        public int AssetCategoryId { get; set; }
        public string AssetCategory { get; set; }

        public string Remarks { get; set; }
        public string Status { get; set; }
        public int? ApprovedBy { get; set; }
        public string ApproverName { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string ApproverRemarks { get; set; }
        public string OASCode { get; set; }
        public int? VendorId { get; set; }
        public string Vendor { get; set; }
        
        public string VendorSAPCode { get; set; }
        public decimal? Amount { get; set; }
        public int? Installment { get; set; }
        public int ApprovalStageId { get; set; }
        public bool IsActive { get; set; }

        public string RequestNumber { get; set; }
        public DateTime RequestDate { get; set; }

        public string HeaderStatus { get; set; }

        public int DepartmentId { get; set; }
        public string Department { get; set; }

        public int OrganizationId { get; set; }
        public string Organization { get; set; }

        public int WarehouseId { get; set; }
        public string Warehouse { get; set; }

        public long CreatedBy { get; set; }
        public string WorkdayId { get; set; }
        public string CreatedName { get; set; }


        public DateTime CreatedDate { get; set; }

        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public bool IsDeleted { get; set; }
        public long? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        [NotMapped]
        public List<AssetAmortizationQuotationDocument>  AmortizationQuotationDocuments { get; set; }
        [NotMapped]
        public List<AssetAmortizationPurchaseOrderDocument>  AmortizationPurchaseOrderDocuments { get; set; }
        [NotMapped]
        public List<AssetAmortizationInstallment> AssetAmortizationInstallments { get; set; }
    }
}
