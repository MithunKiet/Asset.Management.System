using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto.Accessory
{
    public record AccessoryInventoryDetailViewEligibleForReturnDto
    {
        public int TransactionId { get; set; }
        public Guid RequestId { get; set; }
        public int AssetInventoryId { get; set; }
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
        public int? Quantity { get; set; }
        public string Unit { get; set; }
        public decimal? Price { get; set; }
        public string Remark0 { get; set; }
        public int? StatusId { get; set; }
        public string Status { get; set; }
        public DateTime AssignedDate { get; set; }
        public int AssignedByUserId { get; set; }
        public string WorkdayId { get; set; }
        public string EmployeeCode { get; set; }
        public string AssignedByUser { get; set; }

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
