using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Views.Accessories
{
    public class UserAccessoryTransactionView
    {
        public int Id { get; set; }

        public Guid RequestId { get; set; }

        public int AccessoryInventoryDetailId { get; set; }

        public int AccessoryMasterId { get; set; }
        public string AccessoryName { get; set; }
        public string BrandName { get; set; }

        public string SerialNumber { get; set; }
        public int Quantity { get; set; }

        public decimal ReplacementCycleInYears { get; set; }

        public int? AssetInventoryId { get; set; }
        public string AssetName { get; set; }
        public string AssetSerialNumber { get; set; }

        public int? UserAssetTransactionId { get; set; }

        public int TransactionTypeId { get; set; }
        public string TransactionType { get; set; }

        public int StatusId { get; set; }

        public int? TransferredToUserId { get; set; }
        public int? TargetUserId { get; set; }

        public string FullName { get; set; }
        public string WorkdayId { get; set; }
        public string EmployeeCode { get; set; }

        public string OfficialEmail { get; set; }
        public string PersonalPhoneNumber { get; set; }

        public string DepartmentName { get; set; }
        public string BranchName { get; set; }
        public string LocationName { get; set; }

        public int ProcessedById { get; set; }

        public DateTime TransactionTimestamp { get; set; }

        public int? ReturnConditionId { get; set; }

        public string Remarks { get; set; }

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }

        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public bool IsDeleted { get; set; }

        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }

        public int? ParentTransactionId { get; set; }

        public int OrganizationId { get; set; }
        public int DepartmentId { get; set; }

        public string TransferRemark { get; set; }
    }
}
