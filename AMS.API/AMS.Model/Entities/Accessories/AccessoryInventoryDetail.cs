using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Accessories
{
    public class AccessoryInventoryDetail
    {
        public int Id { get; set; }
        public int AccessoryInventoryHeaderId { get; set; }
        public int AccessoryId { get; set; }
        public int? BrandId { get; set; }
        public int? ModelId { get; set; }
        public string? Description { get; set; }
        public string SerialNumber { get; set; }
        public string HSNSACCode { get; set; }
        public int Quantity { get; set; } = 0; // Default value
        public string Unit { get; set; }
        public decimal Price { get; set; } = 0.00M; // Default value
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
        public AccessoryInventoryHeader AccessoryInventoryHeader { get; set; }
    }
}
