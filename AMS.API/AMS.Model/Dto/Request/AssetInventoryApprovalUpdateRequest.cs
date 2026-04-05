using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Request
{
    public class AssetInventoryApprovalUpdateRequest
    {
        public string ReferenceNumber { get; set; }
        public string ApprovalStatus { get; set; }
        public string Remarks { get; set; }
    }
}
