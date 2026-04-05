using AMS.Model.Dto.Logistics.RepairMaintenance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Transfer
{
    public class TransferAssetDto
    {
        public ViewTransferHeadersDto TransferHeader { get; set; }
        public List<ViewTransferDetailsDto> TransferDetails { get; set; }
    }
}
