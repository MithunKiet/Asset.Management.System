using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.GatePassDto
{
    public class GatePassListDto
    {
        public int GatePassId { get; set; }
        public string GatePassNumber { get; set; }
        public string Model { get; set; }
        public string VendorName { get; set; }
        public string VendorAddress { get; set; }
        public string Remark { get; set; }
        public string Purpose { get; set; }
        public string Through { get; set; }
        public int AssetCount { get; set; }
        public string CurrentStatus { get; set; }
        public DateTime CreatedDate { get; set; }
    }

}
