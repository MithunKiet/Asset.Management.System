using AMS.Model.Dto.Request.RaiseRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Views.RaiesRequest
{
    public class ViewRaiseRequestDetail
    {
        public int Id { get; set; }
        public int RaiesRequestHeaderId { get; set; }
        public string ItemType { get; set; }
        public int AssetAccessoryId { get; set; }
        public string ItemName { get; set; }
        public int Quantity { get; set; }

        // Department Approver
        public int? DeptApproverId { get; set; }
        public int? DeptStatusId { get; set; }
        public string DeptApprovalStatusName { get; set; }
        public string DeptRemark { get; set; }
        public DateTime? DeptApprovedDate { get; set; }


        // IT Head Approver
        public int? ITHeadApproverId { get; set; }
        public int? ITHeadStatusId { get; set; }
        public string ITHeadApprovalStatusName { get; set; }
        public string ITHeadRemark { get; set; }
        public DateTime? ITHeadApprovedDate { get; set; }


        // Admin Approver
        public int? AdminApproverId { get; set; }
        public int? AdminStatusId { get; set; }
        public string AdminApprovalStatusName { get; set; }
        public string AdminRemark { get; set; }
        public DateTime? AdminApprovedDate { get; set; }


        



        // General Remarks
        public string Remarks { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }


    }
}
