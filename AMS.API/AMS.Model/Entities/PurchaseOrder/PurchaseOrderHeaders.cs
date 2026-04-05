using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.PurchaseOrder
{
    public class PurchaseOrderHeaders
    {
        public int Id { get; set; }
        public DateTime PurchaseOrderDate { get; set; }
        public string PurchaseOrderNumber { get; set; }
        public int VendorId { get; set; }
        public string? ShippingAddress { get; set; }
        public string? Reference0 { get; set; }
        public string? Reference1 { get; set; }
        public string? Remark { get; set; }
        public string? CKeditorContent { get; set; }
        public int? OrderType { get; set; }
        public string? OASCode { get; set; }
        public int? DepartmentId { get; set; }
        public string? BillingAddress { get; set; }
        public string? OrderPurchaseCode { get; set; }


        public string OASFile { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        public int? CreatedBy { get; set; }
        public bool? IsHeader { get; set; }
        public bool? IsFooter { get; set; }
        public string? Status { get; set; }

        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
