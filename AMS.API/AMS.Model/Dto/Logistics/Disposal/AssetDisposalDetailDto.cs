using AMS.Model.Entities.Logistics.Disposal;
using AMS.Model.Entities.Views.Logistics.Disposal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Disposal
{
    public class AssetDisposalDetailDto
    {
        public AssetDisposalRequestHeaderView AssetDisposalHeader { get; set; }
        public List<AssetDisposalRequestDetailView> AssetDisposalDetails { get; set; }
        public List<AssetDisposalDocument> DisposalDocument { get; set; }
        public List<AssetDisposalQuotationDocument> QuotationDocument { get; set; }
    }
}
