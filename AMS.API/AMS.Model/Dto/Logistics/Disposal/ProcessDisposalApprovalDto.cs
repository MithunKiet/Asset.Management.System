using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Disposal
{
    public class ProcessDisposalApprovalDto
    {
        public string Action { get; set; }
        public List<AssetDisposalItemMetaData>  AssetDisposalItems { get; set; }
    }
}
