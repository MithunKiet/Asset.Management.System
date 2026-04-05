using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Disposal
{
    public record DisposalItemsDataDto
    {
        public int Id { get; set; }
        public int AssetInventoryId { get; set; }
        public string OASCode { get; set; } = string.Empty;
        public string Remarks { get; set; } = string.Empty;
    }
}
