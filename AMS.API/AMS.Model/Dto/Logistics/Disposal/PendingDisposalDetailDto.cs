using AMS.Model.Entities.Assets;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Disposal
{
    public class DisposalRequestResultDto
    {
        public long Id { get; set; }                // from I.Id or D.Id
        public int AssetInventoryId { get; set; }
        public string Asset { get; set; }
        public string SerialNumber { get; set; }
        public string Remarks { get; set; }
        public string RequestNumber { get; set; }
        public DateTime RequestDate { get; set; }

    }
}
