using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Amortization
{
    public record AmortizationRequestDto
    {
        public List<AssetItemsDto> AssetItems { get; set; }
        public string Remarks { get; set; }
    }
}
