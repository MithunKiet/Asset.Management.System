using AMS.Model.Dto;
using AMS.Model.Dto.Asset;
using AMS.Model.Dto.Logistics.Disposal;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.Request;
using AMS.Model.Dto.Request.Asset;
using AMS.Model.Dto.ViewDto;
using AMS.Model.Response;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository
{
    public interface IAssetService
    {
        #region Asset Masters
        Task<Response<AssetMasterDto>> CreateAssetAsync(AssetMasterDto asset);
        Task<Response<List<AssetDto>>> GetAssetAsync();
        Task<Response<List<AssetDto>>> GetActiveAssetAsync();
        Task<Response<List<AssetDto>>> GetAssetByUserContextAsync();
        Task<Response<List<AssetBrandDto>>> GetAssetsByBrandAsync(int brandId);
        Task<Response<AssetDto>> UpdateAssetStatusAsync(int id, int userId);
        Task<Response<AssetDto>> DeleteAssetAsync(int id, int userId);
        Task<Response<List<AssetCategoryMasterDto>>> GetAssetCategoryAsync(string userId);
        Task<Response<string>> FatchDepartmentAssetCodeAsync(int ownershipId, int assetId, string userId);
        Task<Response<string>> FatchSapCodeAsync(int ownershipId, int assetId, string userId);

        Task<byte[]> GenerateAssetQRCodeAsync(string serialNumber, string referer, string projectRoot);
        Task<Response<object>> GetAssetQRLabelDataAsync(AssetQRFilterDataDto assetReq, string referer, string projectRoot);





        #endregion


        #region Asset Name Variation
        Task<Response<AssetDescriptionReqDto>> CreateAssetDescriptionAsync(AssetDescriptionReqDto asset);
        Task<Response<List<AssetNameVariationViewDto>>> GetAssetDescriptionAsync();
        Task<Response<AssetNameVariationViewDto>> UpdateAssetDescriptionStatusAsync(int id, int userId);
        Task<Response<AssetNameVariationViewDto>> DeleteAssetDescriptionAsync(int id, int userId);
        Task<byte[]> ExcelExportAsync();
        Task<Response<List<AssetCategoryMasterDto>>> GetAssetsCategoryMasterAsync();

        Task<byte[]> ExportAssetReportAsync(AssetFilterDataDto filter);
        #endregion



    }
}
