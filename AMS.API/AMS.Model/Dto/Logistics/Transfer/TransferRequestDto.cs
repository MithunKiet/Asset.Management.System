using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Transfer
{
    public record TransferRequestDto
    {
        public int Id { get; set; }
        public int AssetInventoryId { get; set; }
        public int ToWarehouseId { get; set; }
        public string Remarks { get; set; }
    }
}
