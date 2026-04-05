using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Dashboard.User
{
    public class SummaryDto
    {
        public int TotalAssets { get; set; }
        public int TotalAccessories { get; set; }
        public int TotalDatacards { get; set; }
        public int TotalSoftware { get; set; }
    }
}
