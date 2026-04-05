using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.GatePassDto
{
    public class GatePassApprovalDto
    {
        public int GatePassId { get; set; }
        public string LevelName { get; set; }
        public int LevelOrder { get; set; }
        public int ApproverUserId { get; set; }
        public string ApproverName { get; set; }
        
        public string Status { get; set; }
        public string Remark { get; set; }
        public DateTime? ActionDate { get; set; }
    }

}
