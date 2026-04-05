using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.PurchaseOrder
{
    public class PurchaseOrderDetails
    {
        public int? Id { get; set; }
        public int? PurchaseOrderId { get; set; } // Foreign key to PurchaseOrderHeader
        public string? AssetOrAccessory { get; set; }
        public string? Description0 { get; set; }
        public string? Description1 { get; set; }
        public decimal? UnitPrice { get; set; }
        public int? Quantity { get; set; }
        public bool? IsActive { get; set; }
        public int? DisplayOrder { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool? IsDeleted { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
