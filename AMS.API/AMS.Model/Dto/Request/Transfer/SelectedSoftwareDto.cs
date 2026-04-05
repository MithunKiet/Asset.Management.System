using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request.Transfer
{
    public class SelectedSoftwareDto
    {
        public int SoftwareTransId { get; set; }
        public int? TransactionId { get; set; } //"New Software Id"
        public string Type { get; set; } // "Software"
    }
}
