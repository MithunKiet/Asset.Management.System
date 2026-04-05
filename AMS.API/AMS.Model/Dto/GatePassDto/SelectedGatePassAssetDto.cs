using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.GatePassDto
{
    public class SelectedGatePassAssetDto
    {
        public int AssetInventoryId { get; set; }
        public string AdminAssetCode { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string Asset { get; set; } = string.Empty;
        public string AssetType { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public decimal? OriginalValue { get; set; }

    }

}
