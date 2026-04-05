using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Entities.Views.Transaction
{
    public class ViewUserAssetTransaction
    {
        public int Id { get; init; }
        public int AssetInventoryId { get; init; }
        public int TransactionTypeId { get; init; }
        public string TransactionType { get; init; } = string.Empty;
        public int StatusId { get; init; }
        public int? TransferredToUserId { get; init; }
        public int UserId { get; init; }
        public string UserName { get; init; } = string.Empty;
        public int ProcessedById { get; init; }
        public DateTime TransactionTimestamp { get; init; }
        public int? ReturnConditionId { get; init; }
        public string ReturnCondition { get; init; } = string.Empty;
        public int Quantity { get; init; }
        public bool IsDataCardEligible { get; init; }
        public string PreviousSerialNumber { get; init; } = string.Empty;
        public int? JustificationCriteriaId { get; init; }
        public int? AssetAgeId { get; init; }
        public string Remarks { get; init; } = string.Empty;
        public bool HasAcknowledgement { get; init; }
        public bool IsActive { get; init; }
        public int CreatedBy { get; init; }
        public DateTime CreatedDate { get; init; }
        public int? ParentTransactionId { get; init; }
        public int OrganizationId { get; init; }
        public int DepartmentId { get; init; }
        public string TransferRemark { get; init; } = string.Empty;
    }
}
