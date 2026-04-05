using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.GatePassDto
{
    public class GatePassPdfDto
    {
        public int GatePassId { get; set; }
        public string GatePassNumber { get; set; }
        public string Model { get; set; }
        public string VendorName { get; set; }
        public string VendorAddress { get; set; }
        public string Purpose { get; set; }
        public string Through { get; set; }
        public string Remark { get; set; }
        public string PickupBy { get; set; }
        public string PickupContactNo { get; set; }
        public string FromlocationName { get; set; }
        public string TolocationName { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ReturnableDate { get; set; }
        public string CreatedByName { get; set; }
        public string DepartmentName { get; set; }
        public string WorkdayId { get; set; }
        public string EmployeeCode { get; set; }
        public string Email { get; set; }
        public string BranchName { get; set; }
        public string PersonalPhoneNumber { get; set; }
        public string DesignationName { get; set; }

        public List<GatePassAssetDto> Assets { get; set; }
        public List<GatePassApprovalDto> Approvals { get; set; }
    }
}
