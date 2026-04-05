using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto.PurchaseOrderView
{
    public class ViewPurchaseOrderDto
    {
        public int Id { get; set; }
        public DateTime PurchaseOrderDate { get; set; }
        public int VendorId { get; set; }
        public string? ShippingAddress { get; set; }
        public string? PurchaseOrderNumber { get; set; }
        public string? Reference0 { get; set; }
        public string? Reference1 { get; set; }
        public string? Remark { get; set; }
        public int? OrderType { get; set; }
        public string? OASCode { get; set; }
        public string? OASFile { get; set; }
        public int? DepartmentId { get; set; }
        public string? BillingAddress { get; set; }
        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public string? DepartmentName { get; set; }
        public string? VendorName { get; set; }
        public string? OrderTypeName { get; set; }
        public string? Amount { get; set; }
        public string? Status { get; set; }
        public string? orderPurchaseCode { get; set; }



        //public int DisplayOrder { get; set; }
        //public int? CreatedBy { get; set; }
        //public DateTime CreatedDate { get; set; }
        //public int? UpdatedBy { get; set; }
        //public DateTime? UpdatedDate { get; set; }
        //
        //public int? DeletedBy { get; set; }
        //public DateTime? DeletedDate { get; set; }

    }

}
