using AMS.Model.Dto;
using AMS.Model.Dto.Logistics.Amortization;
using AMS.Model.Dto.Request.Asset;
using AMS.Model.Dto.Request.Asset.logistics;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Dto.ViewDto.Asset;
using AMS.Model.Dto.ViewDto.Transaction;
using AMS.Model.Entities.Views;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using AMS.Service.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static AMS.Service.Repository.InventoryService;

namespace AMS.Service.IRepository
{
    public interface IInventoryService
    {
        #region ───── CRUD Operations ─────

        Task<Response<AssetInventoryReqDto>> CreateAssetInventoryAsync(AssetInventoryReqDto asset, string userId);
        Task<Response<LocationDto>> DeleteAssetInventoryAsync(int id, int userId);
        Task<Response<ViewAssetInventoryDto>> GetAssetInventoryByIdAsync(int id);
        Task<Response<ViewAssetInventoryDto>> GetAssetInventoryBySerialNumberAsync(string serialNumber);
        Task<Response<List<ViewAssetInventoryDto>>> GetAssetInventoryAsync();

        #endregion

        #region ───── Pagination & Filtering ─────

        Task<PagedList<ViewAssetInventoryDto>> RetrievePaginatedAssetInventoriesAsync(AssetInventoryParams inventoryParams, string userId);
        Task<PagedList<ViewAssetInventoryDto>> RetrievePaginatedAllocatedAssetInventoriesAsync(
            AssetInventoryParams inventoryParams, int assetId, bool isAssigned, string userId
        );

        #endregion

        #region ───── Import & Export ─────

        Task<Response<object>> ValidateAssetExcelAndDumpAsync(Stream fileStream);
        Task<Response<object>> ImportAssetInventoryAsync(string requestNumber, bool updateSapAdminCode, string userId);
        //Task<byte[]> ExportAssetInventoryTemplate();
        Task<byte[]> ExportAssetInventoryTemplate();
        Task<byte[]> ExcelExportAsync(AssetInventoryParams inventoryParams);

 
        #endregion

        #region ───── File Upload ─────

 
        

        // ───────────────────────────────
        // File Upload
        // ───────────────────────────────
 
        Task<Response<string>> UploadOASDocsAsync(IFormFile file, int assetInvId, string rootPath, string baseUrl);
        Task<Response<string>> MoveAmortizedAssetToInventoryAsync(MoveToInventoryDto request);
        #endregion

        #region ───── Reporting ─────

        Task<Response<IEnumerable<dynamic>>> GetAssetPurchaseSummaryAsync(int userId);

        #endregion

        #region ───── Asset Configuration ─────

        Task<Response<object>> ValidateAssetSerialNumberAsync(string serialNumber, CancellationToken cancellationToken = default);
        Task<Response<AssetConfigurationResponse>> GetAssetConfigurationAsync(string serialNumber);
        Task<Response<AssetConfigurationRequestDto>> CreateUpdateAssetConfigurationAsync(AssetConfigurationRequestDto assetconfig, string userId);
        Task<PagedList<ViewAssetInventoryDto>> RetrievePaginatedAssetConfigurationsAsync(AssetInventoryParams inventoryParams, string userId);
        Task<byte[]> ExportAssetConfigurationTemplate();
        Task<Response<object>> ValidateAssetConfigurationExcelAndDumpAsync(Stream fileStream, string userId);
        Task<Response<string>> ImportAssetConfigurationAsync(string requestNumber, string userId);

        #endregion


        #region logistics
        Task<Response<List<RepairMaintenanceAssetInventoryDto>>> GetAssetsByIdentifiersAsync(List<string> assetIdentifiers);
        Task<Response<List<RepairMaintenanceAssetInventoryDto>>> GetEligibleAssetsForRepairAsync(List<string> assetIdentifiers);
        Task<Response<List<RepairMaintenanceAssetInventoryDto>>> GetEligibleAssetsForTransferAsync(List<string> assetIdentifiers);
        Task<Response<List<RepairMaintenanceAssetInventoryDto>>> GetEligibleAssetsForDisposalAsync(List<string> assetIdentifiers);

        #endregion
    }
}
