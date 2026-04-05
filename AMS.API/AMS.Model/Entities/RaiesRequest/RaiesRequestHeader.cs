using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.RaiesRequest
{
    public class RaiesRequestHeader
    {
        public int Id { get; set; }
        public string RequestNumber { get; set; }
        public DateTime RequestDate { get; set; }
        public int? DepartmentalApproverUserId { get; set; }
        public int? DepartmentalApprovalStatusId { get; set; }
        public DateTime? DepartmentalApprovalDate { get; set; }
        public string DepartmentalHODRemarks { get; set; }
        public int? ITDepartmentHODUserId { get; set; }
        public int? ITDepartmentHODApprovalStatusId { get; set; }
        public DateTime? ITDepartmentHODApprovalDate { get; set; }
        public string ITDepartmentHODRemarks { get; set; }
        public int? AdminApproverUserId { get; set; }
        public int? AdminApprovalStatusId { get; set; }
        public DateTime? AdminApprovalDate { get; set; }
        public string AdminRemarks { get; set; }
        public int? RequestStatusId { get; set; }
        public DateTime? CompletedDate { get; set; }
        public bool IsActive { get; set; }
        public int? OrganizationId { get; set; }
        public int? DepartmentId { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
