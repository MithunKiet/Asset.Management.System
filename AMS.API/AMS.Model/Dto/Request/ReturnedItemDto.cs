using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request
{
    public record ReturnedItemDto
    {
        public int Type { get; set; }
        public int TransactionId { get; set; }
        public int Id { get; set; }
        public int StockCategoryId { get; set; }
        public int ConditionId { get; set; }
        public string Remarks { get; set; }
        public DateTime ReturnedOn { get; set; }
        public int AssetStatusId { get; set; }

    }
}
