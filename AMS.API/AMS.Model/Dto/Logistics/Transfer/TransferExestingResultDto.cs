using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Transfer
{
    public class TransferExestingResultDto
    {
        public int AssetInventoryId { get; set; }
        public string Asset { get; set; }
        public string SerialNumber { get; set; }
        public string WareHouseName { get; set; }
        public string WareHouseCode	 { get; set; }
        public string WareHousePlantCode { get; set; }
        public string Remarks { get; set; }
        public int AssetRepairMaintenanceRequestId { get; set; }
        public string RequestNumber { get; set; }
        public DateTime RequestDate { get; set; }
    }
}
