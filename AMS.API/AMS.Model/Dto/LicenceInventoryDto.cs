using AMS.Model.Dto.Request.PurchaseOrder;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto
{
    public class LicenceInventoryDto
    {
        public int Id { get; set; }
        public int SoftwareModelId { get; set; }
        public string LicenceNumber { get; set; }
        public string SoftwareName { get; set; }
        public string SerialNumber { get; set; }
        public int? Quantity { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public DateTime? AllocatedDate { get; set; }
        public int VendorId { get; set; }
        public string LicenceType { get; set; }
        public int LicenceTypeId { get; set; }
        public int SoftwareTypeId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public DateTime? RenewalDate { get; set; }
        public decimal Cost { get; set; }

        public string InvoiceNumber { get; set; }

        [Required]
        public bool IsAssigned { get; set; } = false;
        public int? DepartmentId { get; set; }
        public int? OrganizationId { get; set; }
        public string Remark { get; set; }
        public string AboutSoftware { get; set; }
        public string LicenseKey { get; set; }
        public string OasCode { get; set; }
        public string SoftwareCode { get; set; }
        public string SapCode { get; set; }

        [Required]
        public int StatusId { get; set; } = 1;
        [Required]
        public bool IsActive { get; set; } = true;

        public int DisplayOrder { get; set; } = 0;
        public int? CreatedBy { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }

        [Required]
        public bool IsDeleted { get; set; } = false;
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }

        [System.Text.Json.Serialization.JsonIgnore]
        [Newtonsoft.Json.JsonIgnore]
        public string MetadataJson { get; set; }

        [System.Text.Json.Serialization.JsonIgnore]
        [Newtonsoft.Json.JsonIgnore]
        public IFormFile FileImport { get; set; }

        public string DocPath { get; set; }              // e.g. "/uploads/software/abc.pdf"
        public string FileOriginalName { get; set; }     // "Invoice123.pdf"
        public string FileStoredName { get; set; }       // "GUID.ext"
        public long? FileSizeBytes { get; set; }
        public string FileContentType { get; set; }

        public List<SoftwareLicenseDataDto> SoftwareLicenseDataDto { get; set; }

    }

    public class SoftwareLicenseDataDto
    {
        public int? Id { get; set; }
        public int? SoftwareModelId { get; set; }
        public string LicenseKey { get; set; }

    }

}
