using AMS.Model.Dto.Logistics.Disposal;
using AMS.Model.Dto.Logistics.RepairMaintenance;
using AMS.Model.Dto.Logistics.Transfer;
using AMS.Model.Helper;
using AMS.Model.Pagging.Logistics;
using AMS.Model.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository.Logistics.Reports
{
   public  interface IAssetDisposalReportService
    {
        #region for BLM
        Task<Response<List<ViewAssetDisposalDetailsDto>>> FetchAssetDisposalReportAsync(DisposalRequestFilterDto filter);
        Task<byte[]> ExportDisposalReportAsync(DisposalRequestFilterDto filter);
        Task<PagedList<AssetDisposalRequestDetailViewDto>> GetPaginatedDisposalRequestsAsync(DisposalParams filter);
        Task<byte[]> DisposalExcelExportAsync(DisposalParams @params);
        #endregion
    }
}
