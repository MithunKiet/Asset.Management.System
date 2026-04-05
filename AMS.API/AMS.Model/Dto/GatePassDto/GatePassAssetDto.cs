using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.GatePassDto
{
    public class GatePassAssetDto
    {
        public int AssetInventoryId { get; set; }
        public string AdminAssetCode { get; set; }
        public string SerialNumber { get; set; }
        public string Asset { get; set; }
        public string AssetType { get; set; }
        public string Model { get; set; }
        public decimal OriginalValue { get; set; }

    }

}
