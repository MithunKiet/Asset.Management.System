using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto.Asset
{
    public record AssetInventoryViewDto
    {
        public int TransactionId { get; set; }
        public int Id { get; set; }
        public string SystemCode { get; set; }
        public string SAPCode { get; set; }
        public string AdminAssetCode { get; set; }
        public string DepartmentAssetCode { get; set; }
        public string SerialNumber { get; set; }
        public int Quantity { get; set; }
        public DateTime PurchaseDate { get; set; }
        public decimal OriginalValue { get; set; }
        public int Warranty { get; set; }
        public string OASCode { get; set; }
        public string OASFile { get; set; }
        public bool IsAssigned { get; set; }
        public string WorkdayId { get; set; }
        public string EmployeeCode { get; set; }
        public string LastAssignedUser { get; set; }
        public string Email { get; set; }
        public string HRPosition { get; set; }
        public string ContactNumber { get; set; }
        public DateTime? AllocatedDate { get; set; }
        public int? ReturnConditionId { get; set; }
        public int? PreviouslyUserId { get; set; }
        public string PreviouslyUser { get; set; }
        public DateTime? ReturnedDate { get; set; }
        public int? ReturnedToUserId { get; set; }
        public string ReturnedToUser { get; set; }
        public int AssetId { get; set; }
        public string Asset { get; set; }
        public int TypeId { get; set; }
        public string AssetType { get; set; }
        public int CategoryId { get; set; }
        public string AssetCategory { get; set; }
        public string AssetCondition { get; set; }
        public int BrandId { get; set; }
        public string Brand { get; set; }
        public int ModelId { get; set; }
        public string Model { get; set; }
        public int BranchId { get; set; }
        public string Branch { get; set; }
        public int LocationId { get; set; }
        public string Location { get; set; }
        public int DepartmentId { get; set; }
        public string Department { get; set; }
        public int OrganizationId { get; set; }
        public string Organization { get; set; }
        public string Remark { get; set; }
        public string Remark0 { get; set; }
        public int? ConditionId { get; set; }
        public int? OwnershipId { get; set; }
        public int StatusId { get; set; }
        public string Status { get; set; }
        public int AssetStatusId { get; set; }
        public string AssetStatus { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
    }
}
