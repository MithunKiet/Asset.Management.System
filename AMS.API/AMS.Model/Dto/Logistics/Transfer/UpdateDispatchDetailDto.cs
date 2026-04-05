using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Transfer
{
    public class UpdateDispatchDetailDto
    {
        public int TransferDetailId { get; set; }    
        public string LRNumber { get; set; }     
        public DateTime LRDate { get; set; }     
        public string InvoiceOrChallanNo { get; set; }
    }
}
