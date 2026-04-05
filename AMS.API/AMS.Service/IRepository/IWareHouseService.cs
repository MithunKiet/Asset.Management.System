using AMS.Model.Dto.Logistics;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Pagging.Logistics;
using AMS.Model.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository
{
    public interface IWareHouseService
    {
        Task<Response<WareHouseRequestDto>> ManageWarehouseAsync(WareHouseRequestDto @params);
        Task<Response<object>> GetAllWarehousesAsync();
        Task<Response<object>> GetActiveWarehousesAsync();
        Task<Response<object>> GetActiveWarehousesByRegionIdAsync(int regionId);
        Task<PagedList<ViewWareHouseDto>> RetrievePaginatedWarehouseAsync(WarehouseParam @params, string userId);
        Task<Response<dynamic>> UpdateWarehouseStatusAsync(int id);
        Task<Response<dynamic>> DeleteWarehouseAsync(int id);
        Task<byte[]> ExcelExportAsync(WarehouseParam @params);



        Task<Response<WarehouseInfraRequestDto>> ManageWarehouseInfrastructureAsync(WarehouseInfraRequestDto @params);
        Task<PagedList<WarehouseInfrastructureSummaryDto>> RetrievePaginatedWarehouseInfrastructureAsync(WarehouseInfrastructureParam @params);
        Task<byte[]> WarehouseInfrastructureSummaryExcelExportAsync(WarehouseInfrastructureParam @params);

        

    }
}
