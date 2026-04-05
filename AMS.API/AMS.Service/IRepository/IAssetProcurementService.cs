using AMS.Model.Dto.Asset;
using AMS.Model.Dto.Request.AssetProcurement;
using AMS.Model.Dto.ViewDto.Asset;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository
{
    public interface IAssetProcurementService
    {
        Task<Response<int>> SaveAssetProcurementAsync(AssetProcurementRequestDto request);
        Task<PagedList<AssetProcurementDetailViewDto>> RetrievePaginatedAssetProcurementAsync(AssetProcurementParam param);
        Task<Response<AssetProcurementAggregateDto>> GetAssetProcurementByIdAsync(int id);
        Task<Response<bool>> CloseFinancialYearAsync(string fromFinancialYear);
        Task<byte[]> ExcelExportAsync(AssetProcurementParam @params);

    }
}
