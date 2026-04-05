using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request.PurchaseOrder
{
    public class PurchaseOrderReqDto
    {
        public int Id { get; set; }
        public DateTime PurchaseOrderDate { get; set; }
        public int VendorId { get; set; }
        public string? ShippingAddress { get; set; }
        public string? Reference0 { get; set; }
        public string? Reference1 { get; set; }
        public string? Remark { get; set; }
        public int? OrderType { get; set; }
        public string? OASCode { get; set; }
        public int? DepartmentId { get; set; }
        public string? BillingAddress { get; set; }
        public string? Amount { get; set; }
        public int? IsDraft { get; set; }
        public bool? IsHeader { get; set; }
        public bool? IsFooter { get; set; }
        public string? Status { get; set; }


        public List<PurchaseOrderDetailsDto> purchaseOrderDetailsDtos { get; set; }

        public List<PurchaseOrderTermAndConditionsDto> purchaseOrderTermAndConditionsDtos { get; set; }

        public List<ScopeOfWorkDto> scopeOfWorkDtos { get; set; }

        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        public string CkeditorContent { get; set; }
        public string OrderPurchaseCode { get; set; }


    }

    public class PurchaseOrderDetailsDto
    {
        public int? Id { get; set; }
        public int? PurchaseOrderId { get; set; }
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

    public class PurchaseOrderTermAndConditionsDto
    {
        public int? Id { get; set; }
        public int? PurchaseOrderId { get; set; }
        public string Descriptions { get; set; } = string.Empty;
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

    public class ScopeOfWorkDto
    {
        public int? Id { get; set; }
        public int? PurchaseOrderId { get; set; }
        public string ScopeOfWork { get; set; } = string.Empty;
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
