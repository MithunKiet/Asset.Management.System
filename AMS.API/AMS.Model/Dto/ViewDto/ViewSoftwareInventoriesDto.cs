using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto
{
    public class ViewSoftwareInventoriesDto
    {
        public int Id { get; set; }
        public int? SoftwareModelId { get; set; }
        public string SoftwareName { get; set; }
        public string SerialNumber { get; set; }
        public string? LicenseKey { get; set; }
        public int? Quantity { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public int? VendorId { get; set; }
        //public int? LicenceType { get; set; }
        public DateTime? ToDate { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? RenewalDate { get; set; }
        //public decimal? OriginalValue { get; set; }

        [Required]
        public bool IsAssigned { get; set; } = false;
        public int? DepartmentId { get; set; }
        public int? OrganizationId { get; set; }
        public string Remark { get; set; }
        public string SoftwareStatus { get; set; }
        public string AboutSoftware { get; set; }
        public string WorkdayId { get; set; }
        public Decimal? Cost { get; set; }
        public string Branch { get; set; }
        public string Location { get; set; }

        public string DepartmentName { get; set; }
        public string Department { get; set; }
        public string OrganizationName { get; set; }

        [Required]
        public int StatusId { get; set; } = 1;
        [Required]
        public bool IsActive { get; set; } = true;

        
        

        public int LicenceTypeId { get; set; }
        public string LicenceType { get; set; }

        public string VendorName { get; set; }
        

        public int? LastUserId { get; set; }

        public string EmployeeCode { get; set; }
        public string LastAssignedUser { get; set; }
        public string Email { get; set; }
        public int? DesignationId { get; set; }
        public string HRPosition { get; set; }
        public string ContactNumber { get; set; }

        public DateTime? AllocatedDate { get; set; }

        public int? PreviouslyUserId { get; set; }
        public string PreviouslyUser { get; set; }
        public DateTime? ReturnedDate { get; set; }
        public int? ReturnedToUserId { get; set; }
        public string ReturnedToUser { get; set; }
        public string InvoiceNumber { get; set; }

        public string? DocPath { get; set; }
        public string? FileOriginalName { get; set; }
        public string? FileContentType { get; set; }
        public string? OasCode { get; set; }
        public string? SapCode { get; set; }
        public string? SoftwareCode { get; set; }

        public bool IsDeleted { get; set; }

    }
}
