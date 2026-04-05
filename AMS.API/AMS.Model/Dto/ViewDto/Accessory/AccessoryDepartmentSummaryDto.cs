using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.ViewDto.Accessory
{
    public class AccessoryDepartmentSummaryDto
    {
        public int SerialNo { get; set; }
        public string AccessoryCode { get; set; }
        public string ItemName { get; set; }
        public string Brand { get; set; }
        public int TotalQuantity { get; set; }
        public int Stock { get; set; }
        public int UsedQuantity { get; set; }

        // Dynamic Department Columns
        public Dictionary<string, object> DepartmentWise { get; set; }
    }

}
