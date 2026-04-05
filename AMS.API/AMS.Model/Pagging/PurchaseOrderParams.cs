using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Pagging
{
    public class PurchaseOrderParams: PaginationParams
    {
        // public string PurchaseOrderNumber { get; set; }

        public int Id { get; set; }
        public DateTime PurchaseOrderDate { get; set; }
        public string? ShippingAddress { get; set; }
        public string? Reference0 { get; set; }
        public string? Reference1 { get; set; }
        public string? Remark { get; set; }
       // public int? OrderType { get; set; }
        public string? OASCode { get; set; }
      //  public int? DepartmentId { get; set; }
        public string? BillingAddress { get; set; }
        public string? DepartmentName { get; set; }
        public string? VendorName { get; set; }
        public string? OrderTypeName { get; set; }
        public string? orderPurchaseCode { get; set; }
        public string? amount { get; set; }
        public string? Status { get; set; }

    }
}
