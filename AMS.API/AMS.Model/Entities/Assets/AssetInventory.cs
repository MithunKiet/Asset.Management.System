using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Assets
{
    public class AssetInventory
    {
        public int Id { get; set; }
        public string SystemCode { get; set; }
        public string SAPCode { get; set; }
        public string AdminAssetCode { get; set; }
        public string DepartmentAssetCode { get; set; }
        public string SerialNumber { get; set; }
        public int? Quantity { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal? OriginalValue { get; set; }
        public int? Warranty { get; set; }
        public string OASCode { get; set; }
        public string OASFile { get; set; }
        public bool IsAssigned { get; set; } = false;
        public int AssetId { get; set; }
        public int BrandId { get; set; }
        public int ModelId { get; set; }
        public int BranchId { get; set; }
        public int LocationId { get; set; }
        public int? DepartmentId { get; set; }
        public int? OrganizationId { get; set; }
        public string Remark { get; set; }
        public string Remark0 { get; set; }
        public int? ConditionId { get; set; }
        public int? OwnershipId { get; set; }
        public int? StatusId { get; set; } = 1;
        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; } = 0;
        public int? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; } = false;
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
