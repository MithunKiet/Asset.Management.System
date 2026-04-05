using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Amortization
{
    public record AmortizationApprovalDto
    {
        public int DetailId { get; set; }
        public bool IsAmortization { get; set; }
        public string ApproverRemarks { get; set; }
    }
}
