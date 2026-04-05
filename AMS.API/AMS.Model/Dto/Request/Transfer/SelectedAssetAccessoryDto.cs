using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request.Transfer
{
    public record SelectedAssetAccessoryDto
    {
        public int TransactionId { get; set; }
        public string Type { get; set; } // "Asset" or "Accessory"
    }
}
