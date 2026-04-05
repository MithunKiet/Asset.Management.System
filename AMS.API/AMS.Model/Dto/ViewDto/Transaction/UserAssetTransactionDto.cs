using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto.Transaction
{
    public record UserAssetTransactionDto
    {
        public int Id { get; init; }
        public int AssetInventoryId { get; init; }
        public int TransactionTypeId { get; init; }
        public string TransactionType { get; init; } = string.Empty;
        public int StatusId { get; init; }
        public int? TransferredToUserId { get; init; }
        public int UserId { get; init; }
        public string UserName { get; init; } = string.Empty;
        public DateTime TransactionTimestamp { get; init; }
        public int? ReturnConditionId { get; init; }
        public string ReturnCondition { get; init; } = string.Empty;
    }
}
