using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Exports
{
    public class ExcelSoftwareDto
    {
        public string? SoftwareName { get; set; }
        public string? VendorName { get; set; }
        public string? DepartmentName { get; set; }
        public string? OASCode { get; set; }
        public string? SAPCode { get; set; }
        public string? Cost { get; set; }
        public string? SerialNumber { get; set; }
        public string? LicenceType { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime PurchaseDate { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime ToDate { get; set; }
        public DateTime AllocatedDate { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? LastAssignedUser { get; set; }
        public string? PreviouslyUser { get; set; }
        public string? Email { get; set; }
        public string? Branch { get; set; }
        public string? Location { get; set; }
        public string? Department { get; set; }

        public string? Remark { get; set; }
        public string? AboutSoftware { get; set; }
        public string? SoftwareStatus { get; set; }
        public string? Search { get; set; }
    }
}
