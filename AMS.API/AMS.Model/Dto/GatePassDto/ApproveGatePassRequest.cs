using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.GatePassDto
{
    public class ApproveGatePassRequest
    {
        public int GatePassId { get; set; }
        public string Remark { get; set; }
        public string Action { get; set; } // "Approved" or "Rejected"
    }
}
