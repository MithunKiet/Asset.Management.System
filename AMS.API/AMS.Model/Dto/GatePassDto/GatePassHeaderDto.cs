using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.GatePassDto
{
    [NotMapped]
    public class GatePassHeaderDto
    {
        public int Id { get; set; }
        public int OrganizationId { get; set; }
        public int DepartmentId { get; set; }
        public DateTime GatePassCreationDate { get; set; }
        public int ReturnType { get; set; }             // "Returnable" / "NonReturnable"
        public int TransportationMode { get; set; }     // "Porter" / "Truck"
        public DateTime? ExpectedDateOfReturn { get; set; }
        public DateTime? ActualDateOfReturn { get; set; }
        public string MaterialBeingSentTo { get; set; }
        public string PersonName { get; set; }
        public string EmailId { get; set; }
        public string MobileNumber { get; set; }
        public string Remark { get; set; }
        public int VendorId { get; set; }
        public bool ApprovedByAdmin { get; set; }
        public bool ApprovedByITHod { get; set; }
        public int AdminId { get; set; }
        public int ITHodId { get; set; }
        public DateTime? AdminApprovalDate { get; set; }
        public DateTime? ITHodApprovalDate { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public string DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }

        [NotMapped]
        public List<GatePassDetailsDto> gatePassDetailsDtos { get; set; }

    }
}
