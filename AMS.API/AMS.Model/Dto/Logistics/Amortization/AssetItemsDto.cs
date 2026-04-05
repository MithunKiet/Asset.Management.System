using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Amortization
{
     public record AssetItemsDto
    {
        public int AssetId { get; set; }
        public int Quantity { get; set; }
    }
}
