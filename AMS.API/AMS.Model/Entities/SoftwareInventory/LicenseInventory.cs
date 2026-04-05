using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.SoftwareInventory
{
    public class LicenseInventory
    {
        public int Id { get; set; }
        public int SoftwareModelId { get; set; }
        public string? SystemCode { get; set; }
        public string? SAPCode { get; set; }
        public string? AdminAssetCode { get; set; }
        public string? DepartmentAssetCode { get; set; }
        public string? LicenceNumber { get; set; }
        public int? Quantity { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string? VendorName { get; set; }
        public int? LicenceType { get; set; }
        public DateTime? ExpireDate { get; set; }
        public decimal? Price { get; set; }
        public decimal? OriginalValue { get; set; }
        public string? OASCode { get; set; }
        public string? DocPath { get; set; }

        [Required]
        public bool IsAssigned { get; set; } = false;
        public int? DepartmentId { get; set; }
        public int? OrganizationId { get; set; }
        public string? Remark { get; set; }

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

    }
}
