using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto.GatePassView
{
    public class ViewGatePassDto
    {
        public int Id { get; set; }
        public int? OrganizationId { get; set; }
        public int? DepartmentId { get; set; }
        public string OrganizationName { get; set; }
        public string DepartmentName { get; set; }
        public string ITHodName { get; set; }
        public string AdminName { get; set; }
        public DateTime? GatePassCreationDate { get; set; }
        public string ReturnType { get; set; }
        public string TransportationMode { get; set; }
        public DateTime? ExpectedDateOfReturn { get; set; }
        public DateTime? ActualDateOfReturn { get; set; }
        public string MaterialBeingSentTo { get; set; }
        public string PersonName { get; set; }
        public string EmailId { get; set; }
        public string MobileNumber { get; set; }
        public string Remark { get; set; }
        public int? AdminId { get; set; }
        public int? ITHodId { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }

    }
}
