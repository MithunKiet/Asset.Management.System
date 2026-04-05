using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto.Asset.AssetAcknowledge
{
    public record AssetAcknowledgementTransactionDto
    {
        public int Id { get; set; }
        public int AssetInventoryId { get; set; }
        public int TransactionTypeId { get; set; }
        public string TransactionType { get; set; }
        public int StatusId { get; set; }
        public int? TransferredToUserId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public int ProcessedById { get; set; }
        public DateTime TransactionTimestamp { get; set; }
        public int? ReturnConditionId { get; set; }
        public string ReturnCondition { get; set; }
        public int Quantity { get; set; }
        public bool IsDataCardEligible { get; set; }
        public string PreviousSerialNumber { get; set; }
        public int JustificationCriteriaId { get; set; }
        public string JustificationCriteria { get; set; }
        public int AssetAgeId { get; set; }
        public string AssetAge { get; set; }
        public string Remarks { get; set; }
        public bool HasAcknowledgement { get; set; }
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? ParentTransactionId { get; set; }
        public int OrganizationId { get; set; }
        public int DepartmentId { get; set; }
        public string TransferRemark { get; set; }
    }

}
