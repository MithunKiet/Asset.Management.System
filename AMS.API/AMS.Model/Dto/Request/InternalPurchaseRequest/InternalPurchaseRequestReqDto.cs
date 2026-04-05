using System;
using System.Collections.Generic;

namespace AMS.Model.Dto.Request.InternalPurchaseRequest
{
    public record InternalPurchaseRequestReqDto
    {
        public int Id { get; set; }
        public int DepartmentId { get; set; }
        public string Description { get; set; }
        public decimal? Amount { get; set; }
        public string Remark1 { get; set; }
        public string Remark2 { get; set; }
        public List<int> SupplierTypeIds { get; set; } = new List<int>();

        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
