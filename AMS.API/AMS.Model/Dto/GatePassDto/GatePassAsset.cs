using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.GatePassDto
{
    public class GatePassAsset
    {
        public int Id { get; set; }
        public int GatePassId { get; set; }
        public int AssetInventoryId { get; set; }
        public string AdminAssetCode { get; set; }
        public string SerialNumber { get; set; }

        public GatePassHeader GatePassHeader { get; set; }
    }

}
