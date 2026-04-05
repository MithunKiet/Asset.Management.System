using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.GatePassDto
{
    [NotMapped]
    public class GatePassDetailsDto
    {
        public int GatePassId { get; set; }
        public string GatePassNumber { get; set; }
        public string Model { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public string VendorName { get; set; }
        public string VendorAddress { get; set; }
        public string Remark { get; set; }
        public string Through { get; set; }
        public string Purpose { get; set; }
        public string PickupBy { get; set; }
        public long? PickupContactNo { get; set; }
        public DateTime? ReturnableDate { get; set; }

        public string FromlocationName { get; set; }
        public string TolocationName { get; set; }
        public int FromlocationId { get; set; }
        public int TolocationId { get; set; }


        public string EmployeeName { get; set; }
        public string EmployeeCode { get; set; }
        public string WorkdayId { get; set; }
        public string EmployeeEmail { get; set; }
        public string EmployeePhone { get; set; }

        public string CurrentStatus { get; set; }
        public DateTime? CreatedDate { get; set; }

        public string MyApprovalStatus { get; set; }

        public string AssetsJson { get; set; }
        public string ApprovalsJson { get; set; }


        // Parsed Lists
        public List<GatePassAssetDto> Assets { get; set; }
        public List<GatePassApprovalDto> Approvals { get; set; }
    }
}
