using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto.Accessory
{
    public class AccessoryStockSummaryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int TotalQuantity { get; set; }
        public bool IsRequestable { get; set; }

    }
}
