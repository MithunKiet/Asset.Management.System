using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Dashboard.User
{
    public class LaptopDto
    {
        public string Asset { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public DateTime? AllocatedDate { get; set; }
        public string AssetType { get; set; }
    }
}
