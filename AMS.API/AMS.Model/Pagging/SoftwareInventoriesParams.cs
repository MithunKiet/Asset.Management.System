using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Pagging
{

    public class SoftwareInventoriesParams : PaginationParams
    {
        // Existing
        public int? SoftwareModelId { get; set; }
        public int? Quantity { get; set; }    
        public int? VendorId { get; set; }
        public int? OrganizationId { get; set; }
        public int? DepartmentId { get; set; }
        public int? LicenceType { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? InvoiceDate { get; set; }


        public string? Search { get; set; }
        public string? SerialNumber { get; set; }
        public string? DocPath { get; set; }
        public string? SoftwareStatus { get; set; }
        public string? SoftwareName { get; set; }
        public string? VendorName { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? OrganizationName { get; set; }

        public string? OasCode { get; set; }
        public Decimal? Cost { get; set; }



        public string? DepartmentName { get; set; }
        public string? Department { get; set; }

        public string WorkdayId { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public string LastAssignedUser { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string HRPosition { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public string PreviouslyUser { get; set; } = string.Empty;
        public string ReturnedToUser { get; set; } = string.Empty;

        // Organizational Info
        public string Organization { get; set; } = string.Empty;

        public int? IsActive { get; set; }
        public string IsActiveStatus { get; set; }
        public string Branch { get; set; }
        public string Location { get; set; }

        public string? Sort { get; set; }
        public string? SortDir { get; set; } = "desc";
        public DateTime? ReturnedDate { get; set; }
    }

}
