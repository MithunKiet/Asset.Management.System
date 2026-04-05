using AMS.Model.Entities.PurchaseOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto.PurchaseOrderView
{
    public record PoAcknowledgeDetailResponse
    {
        public ViewPurchaseOrderDto po { get; set; }
        public PurchaseOrderHeaders purchaseheader { get; set; }
        public List<PurchaseOrderTermAndConditions> termAndConditions { get; set; }
        public List<PurchaseOrderScopeOfWork> scopeofwork { get; set; }

        public string? VendorName { get; set; }
        public string? VendorAddress { get; set; }
        public string? VendorEmail { get; set; }
        public string? VendorPerson { get; set; }
        public string? VendorNumber { get; set; }


    }
}
