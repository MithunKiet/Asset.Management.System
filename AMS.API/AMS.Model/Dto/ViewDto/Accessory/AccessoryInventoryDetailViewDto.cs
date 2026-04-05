using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto.Accessory
{
    public record AccessoryInventoryDetailViewDto
    {
        public int Id { get; set; }
        public int? AccessoryInventoryHeaderId { get; set; }
        public int? AccessoryId { get; set; }
        public string Accessory { get; set; }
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
        public int? StatusId { get; set; }
        public string Status { get; set; }
        public bool? IsActive { get; set; }
        public int? DisplayOrder { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool? IsDeleted { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
