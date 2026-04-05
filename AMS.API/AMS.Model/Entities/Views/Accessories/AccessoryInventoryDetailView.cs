using AMS.Model.Entities.Accessories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Views.Accessories
{
    public class AccessoryInventoryDetailView
    {
        public int Id { get; set; }
        public int? AccessoryInventoryHeaderId { get; set; }
        public int? AccessoryId { get; set; }
        public string Accessory { get; set; }
        public bool IsRequestable { get; set; }
        public int? BrandId { get; set; }
        public string Brand { get; set; }
        public int? ModelId { get; set; }
        public string Model { get; set; }
        public string Description { get; set; }
        public string SerialNumber { get; set; }
        public string HSNSACCode { get; set; }
        public int? TotalQuantity { get; set; }
        public int? UsedQuantity { get; set; }
        public int? DisposedQuantity { get; set; }
        
        public string Unit { get; set; }
        public decimal? Price { get; set; }
        public string Remark0 { get; set; }
        public int OrganizationId { get; set; }
        public int DepartmentId { get; set; }
        public bool? IsActive { get; set; }
        public int? DisplayOrder { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool? IsDeleted { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        // Navigation property
        public AccessoryInventoryHeaderView AccessoryInventoryHeader { get; set; }
    }
}
