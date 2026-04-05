using AMS.Model.Dto;
using AMS.Model.Dto.Logistics.Amortization;
using AMS.Model.Dto.Logistics.Transfer;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Entities.Logistics.Amortization;
using AMS.Model.Entities.Views.Logistics.TransferAsset;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Pagging.Logistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AMS.Model.Response;

namespace AMS.Service.IRepository.Logistics.Reports
{
    public interface ITransferReportService
    {
        Task<PagedList<TransferReportViewDto>> GetPaginatedTransferReportRequestsAsync(TransferReportParams filter);
        Task<byte[]> TransferReportExcelExportAsync(TransferReportParams inventoryParams);

     
    }
}
