using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request.RaiseRequest
{
    public record RaiseRequestItemDto
    {
        public int Id { get; set; }
        public int RaiesRequestHeaderId { get; set; }
        public string ItemName { get; set; }
        public int Quantity { get; set; }
        public string Remarks { get; set; }
        public string RequestNumber { get; set; }
        public DateTime RequestDate { get; set; }
        public string RequestUser { get; set; }
        public string WorkdayId { get; set; }
        public string EmployeeCode { get; set; }
        public string UserName { get; set; }
        public string RequestDepartment { get; set; }
        public DateTime? LastAllocationDate { get; set; }
        public decimal ReplacementCycleInYears { get; set; }
            
        public int? DepartmentalApproverUserId { get; set; }
        public string DepartmentHOD { get; set; }
        public int? DepartmentalApprovalStatusId { get; set; }
        public string DepartmentalApprovalStatus { get; set; }
        public DateTime? DepartmentalApprovalDate { get; set; }
        public string DepartmentalHODRemarks { get; set; }

        public int? ITDepartmentHODUserId { get; set; }
        public string ITHOD { get; set; }
        public int? ITDepartmentHODApprovalStatusId { get; set; }
        public string ITDepartmentHODApprovalStatus { get; set; }
        public DateTime? ITDepartmentHODApprovalDate { get; set; }
        public string ITDepartmentHODRemarks { get; set; }

        public int? AdminApproverUserId { get; set; }
        public string AdminUser { get; set; }
        public string AdminApprovalStatus { get; set; }
        public DateTime? AdminApprovalDate { get; set; }
        public string AdminRemarks { get; set; }

        public int? RequestStatusId { get; set; }
        public string RequestStatus { get; set; }
        public DateTime? CompletedDate { get; set; }

        public bool IsActive { get; set; }
        public int OrganizationId { get; set; }
        public string Organization { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
