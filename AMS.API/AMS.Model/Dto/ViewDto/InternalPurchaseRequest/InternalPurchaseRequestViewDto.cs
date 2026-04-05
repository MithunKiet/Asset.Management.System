using System;

namespace AMS.Model.Dto.ViewDto.InternalPurchaseRequest
{
    public class InternalPurchaseRequestViewDto
    {
        public int Id { get; set; }
        public string RequestCode { get; set; }
        public int DepartmentId { get; set; }
        public string Department { get; set; }
        public string Description { get; set; }
        public decimal? Amount { get; set; }
        public string Remark1 { get; set; }
        public string Remark2 { get; set; }
        public string SupplierTypes { get; set; }
        public string SupplierTypeIds { get; set; }  // Comma-separated IDs for edit form
        public int? StatusId { get; set; }
        public string StatusName { get; set; }
        public int? CurrentApprovalLevel { get; set; }
        public int? MaxApprovalLevel { get; set; }

        // L1 Approval
        public int? L1ApprovedBy { get; set; }
        public string L1ApprovedByUser { get; set; }
        public DateTime? L1ApprovedDate { get; set; }

        // L2 Approval
        public int? L2ApprovedBy { get; set; }
        public string L2ApprovedByUser { get; set; }
        public DateTime? L2ApprovedDate { get; set; }

        // Rejection
        public int? RejectedBy { get; set; }
        public string RejectedByUser { get; set; }
        public DateTime? RejectedDate { get; set; }
        public string RejectionRemark { get; set; }

        public int CreatedBy { get; set; }
        public string CreatedByUser { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
