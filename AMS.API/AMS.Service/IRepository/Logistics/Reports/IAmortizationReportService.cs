using AMS.Model.Dto.Logistics.Amortization;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Entities.Logistics.Amortization;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Pagging.Logistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository.Logistics.Reports
{
    public interface IAmortizationReportService
    {
        Task<PagedList<AssetAmortizationDetailViewDto>> GetPaginatedAmortizationRequestsAsync(AmortizationParams inventoryParams, string userId);
        Task<byte[]> AmortizationExcelExportAsync(AmortizationParams inventoryParams);
    }
}
