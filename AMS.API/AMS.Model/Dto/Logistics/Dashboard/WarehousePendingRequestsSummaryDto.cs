using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Model.Dto.Logistics.Dashboard
{
    public record WarehousePendingRequestsSummaryDto
    {
        public List<RepairMaintenancePendingDto> RepairItems { get; set; }
        public List<AssetDisposalPendingDto> DisposalItems { get; set; }
        public List<TransferPendingDto> TransferItems { get; set; }
        public List<AmortizationPendingDto> AmortizationItems { get; set; }
    }

}
