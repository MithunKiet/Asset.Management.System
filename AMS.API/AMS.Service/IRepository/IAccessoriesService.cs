using AMS.Model.Dto.Request.Accessories;
using AMS.Model.Dto.ViewDto.Accessory;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using Microsoft.AspNetCore.Http;

namespace AMS.Service.IRepository
{
    public interface IAccessoryService
    {
        #region Accessory

        Task<Response<AccessoryMasterReqDto>> CreateAsync(AccessoryMasterReqDto accessory);
        Task<PagedList<AccessoryMasterDto>> RetrievePaginatedAccessoryAsync(AccessoryMasterParam vendorParams, string userId);
        Task<Response<List<AccessoryMasterDto>>> GetActiveAccessoriesAsync(string userId);
        Task<Response<List<AccessoryStockSummaryDto>>> GetAvailableStockAsync();
        Task<Response<List<AccessoryStockSummaryDto>>> GetRequestableAccessoriesAsync();
        #endregion

        #region Accessory Inventory
        Task<Response<AccessoryHeaderReq>> CreateInventoryAsync(AccessoryHeaderReq vendor);
        Task<Response<AccessoryHeaderReq>> GetAccessoryInventoryAsync(int inventoryId);
        Task<PagedList<AccessoryInventoryHeaderViewDto>> RetrievePaginatedAccessoryInventoryAsync(AccessoryHeaderParam accessoryParams, string userId);
        Task<Response<string>> UploadAccessoryInventoryDocsAsync(IFormFile file, int assetInvId, string rootPath, string baseUrl);


        Task<PagedList<AccessoryInventoryDetailExtendedDto>> RetrievePaginatedAccessoryInventoryDetailExtendedAsync(AccessoryDetailExtendedParam accessoryParams, string userId);
        Task<byte[]> ExportAccessoryInventoryTemplate();
        Task<Response<object>> ValidateAccessoryExcelAndDumpAsync(Stream fileStream, string userId);
        Task<Response<string>> ImportAccessoriesAsync(string requestNumber);
        Task<byte[]> ExcelExportAsync(AccessoryDetailExtendedParam inventoryParams, string userId);
        Task<Response<object>> DeleteAccessoryInventoryAsync(int id);
        #endregion

        #region inventory for Allocation
        Task<Response<List<AvailableAccessoriesDto>>> GetAvailableAccessoriesForAllocationAsync(string userId);
        #endregion

        #region inventory Reports
        Task<byte[]> GetAllocatedAccessorySummaryReport();
        #endregion

        Task<Response<AccessoryMasterDto>> UpdateAccessoryRequestableStatusAsync(int id);

    }
}
