using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request.Asset
{
    public class ProcessAssetInventoryApprovalRequest
    {
        public int HeaderId { get; set; }
        public string Remarks { get; set; }
        public string ApprovalStatus { get; set; } = string.Empty; // "Approve" or "Reject"
    }
}
