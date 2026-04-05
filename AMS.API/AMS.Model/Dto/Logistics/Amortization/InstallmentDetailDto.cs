using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Amortization
{
    public class InstallmentDetailDto
    {
        public AssetAmortizationDetailViewDto  AmortizationDetail { get; set; }
        public List<InstallmentDto> Installments { get; set; }
    }
}
