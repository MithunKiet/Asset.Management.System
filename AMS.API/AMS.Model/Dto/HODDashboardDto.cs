using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto
{
    public record HODDashboardDto
    {
        public int AssetId { get; set; }
        public string Asset { get; set; }
        public int AvailableQuantity { get; set; }
        public int AllocatedQuantity { get; set; }
   
    }
}
