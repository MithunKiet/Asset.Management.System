using AMS.Model.Entities.Logistics.Amortization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Amortization
{
    public class AssetAmortizationDetailDto
    {
        public AssetAmortizationRequestHeaderView AmortizationHeader { get; set; }
        public List<AssetAmortizationRequestDetailView> AmortizationDetail { get; set; }
    }
}
