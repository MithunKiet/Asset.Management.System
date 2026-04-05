using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Accessories
{
    public class AccessoryInventoryHeader
    {
        public int Id { get; set; }
        public int? VendorId { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string? DocPath { get; set; }
        public int? OrganizationId { get; set; }
        public int? DepartmentId { get; set; }
        public string? Remark { get; set; }
        public string? Remark0 { get; set; }
        public int StatusId { get; set; } = 1; // Default value
        public bool IsActive { get; set; } = true; // Default value
        public bool IsDeleted { get; set; } = false; // Default value
        public int DisplayOrder { get; set; } = 0; // Default value
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now; // Default value
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }

        // Navigation property
        public ICollection<AccessoryInventoryDetail> AccessoryInventoryDetails { get; set; } = new List<AccessoryInventoryDetail>();
    }
}
