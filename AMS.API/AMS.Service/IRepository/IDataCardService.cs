using AMS.Model.Dto;
using AMS.Model.Dto.DatacardDto;
using AMS.Model.Dto.Request.Asset;
using AMS.Model.Dto.ViewDto;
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
    public interface IDataCardService
    {
        // ───────────────────────────────
        // CRUD Operations
        // ───────────────────────────────
        Task<Response<DataCardDto>> CreateDataCardAsync(DataCardDto asset, string userId);

        Task<Response<ViewDatacardInventoryDto>> GetdatacardByIdAsync(int id);

        Task<Response<List<AssetDto>>> GetdatacardByUserContextAsync(IdentityContextDto identity);

        Task<PagedList<ViewDatacardInventoryDto>> RetrievePaginateddatacardInverntoriesAsync(DatacardInventoryParams inventoryParams, string userId);
        Task<PagedList<ViewDatacardInventoryDto>> RetrievePaginatedAllocatedDatacardAsync(DatacardInventoryParams inventoryParams, int assetId, bool isAssigned, string userId);

        Task<byte[]> ExcelExportAsync(DatacardInventoryParams inventoryParams, string userId);

        Task<byte[]> ExportDataInventoryTemplate();

        Task<Response<string>> ImportDatacardInventoryAsync(string requestNumber, bool updateSapAdminCode, string userId);

        Task<Response<object>> ValidateDatacardExcelAndDumpAsync(Stream fileStream, string userId);

        Task<Response<List<ServiceProviderDto>>> GetActivteServiceProviderAsync();
        Task<Response<List<ConnectionTypeDto>>> GetActivteConnectionTypeAsync();

        
    }
}
