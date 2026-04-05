using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto.Asset.AssetAcknowledge
{
    public class AssetAcknowledgementDto
    {
        public int UserAssetTransactionId { get; set; }
        public int AssetInventoryId { get; set; }
        public int TargetUserId { get; set; }

        // Asset Info
        public string Asset { get; set; }
        public string AdminAssetCode { get; set; }
        public string DepartmentAssetCode { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public string LastAssignedUser { get; set; }
        public string DepartmentName { get; set; }
        public string Location { get; set; }
        public string Branch { get; set; }

        public int? DeptApproverUserId { get; set; }
        public string DeptApproverUser { get; set; }
        public int? DeptApprovalStatusId { get; set; }
        public string DeptApprovalStatus { get; set; }
        public DateTime? DeptApprovalDate { get; set; }
        public string DeptRemarks { get; set; }

        public int? ITApproverUserId { get; set; }
        public string ITApproverUser { get; set; }
        public int? ITApprovalStatusId { get; set; }
        public string ITApprovalStatus { get; set; }
        public DateTime? ITApprovalDate { get; set; }
        public string ITRemarks { get; set; }

        public int? AdminApproverUserId { get; set; }
        public string AdminApproverUser { get; set; }
        public int? AdminApprovalStatusId { get; set; }
        public string AdminApprovalStatus { get; set; }
        public DateTime? AdminApprovalDate { get; set; }
        public string AdminRemarks { get; set; }

        public int? HRApproverUserId { get; set; }
        public string HRApproverUser { get; set; }
        public int? HRApprovalStatusId { get; set; }
        public string HRApprovalStatus { get; set; }
        public DateTime? HRApprovalDate { get; set; }
        public string HRRemarks { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
    }

}
