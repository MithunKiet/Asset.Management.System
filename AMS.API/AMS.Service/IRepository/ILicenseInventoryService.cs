using AMS.Model.Dto;
using AMS.Model.Dto.Request.Asset;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Dto.ViewDto.Accessory;
using AMS.Model.Entities.Dto;
using AMS.Model.Entities.Views;
using AMS.Model.Helper;
using AMS.Model.Pagging;
using AMS.Model.Response;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository
{
   public interface ILicenseInventoryService
    {
        Task<Response<LicenceInventoryDto>> CreateLicenseInventoryAsync(LicenceInventoryDto software , string userId);

        Task<PagedList<ViewSoftwareInventoriesDto>> RetrievePaginatedLicenseInventoriesAsync(SoftwareInventoriesParams inventoriesParams, string userId);

        Task<Response<SoftwareMasterDto>> CreateLicenseMasterAsync(SoftwareMasterDto softwareMasterDto , string userId);

        Task<Response<List<SoftwareMasterDto>>> GetLicenseMasterAsync();

        Task<Response<string>> FatchDepartmentLicenseCodeAsync(int softwareId, string userId);


        Task<Response<string>> UploadswInvetDocsAsync(IFormFile file, int assetInvId, string rootPath, string baseUrl);

        Task<byte[]> ExcelExportAsync(SoftwareInventoriesParams softwareParams, string userId);
        Task<Response<ViewSoftwareInventoriesDto>> GetLicenseInventoryByIdAsync(int id);

        Task<Response<LicenseInventoriesTransactionDto>> AllocateLicenseAsync(LicenseInventoriesTransactionDto license, string userId);

        Task<Response<List<TransactionTypeDto>>> GetTransactionTypeAsync();

        Task<Response<List<LicenseTypeDto>>> GetLicenseTypeAsync();

        Task<PagedList<V_UserLicenseTransactions>> RetrievePaginatedUserLicenseTransactionAsync(SoftwareInventoriesParams inventoriesParams);

        Task<Response<LicenseInventoriesTransactionDto>> ReturnUserLicenseAsync(LicenseInventoriesTransactionDto license, string userId);

        Task<Response<object>> DeleteSoftwareLicenseAsync(int id);
       
        Task<Response<List<AvailableSoftwareDto>>> GetAvailableSoftwareForAllocationAsync(string userId);

    }
}
