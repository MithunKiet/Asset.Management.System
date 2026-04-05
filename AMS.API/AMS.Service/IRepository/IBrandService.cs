using AMS.Model.Dto.MasterDto;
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
    public interface IBrandService
    {
        Task<Response<BrandMasterDto>> CreateBrandAsync(BrandMasterDto branch, string userId);
        Task<Response<List<BrandDto>>> GetBrandsAsync();
        Task<Response<List<BrandDto>>> GetActiveBrandsAsync();
        Task<Response<List<AssetBrandDto>>> GetBrandsByAssetAsync(int assetId);
        Task<PagedList<BrandDto>> RetrievePaginatedBrandsAsync(BrandParams brandParams);
        Task<byte[]> ExcelExportAsync();
        Task<Response<BrandDto>> UpdateBrandStatusAsync(int id, int userId);
        Task<Response<BrandDto>> DeleteBrandAsync(int id, int userId);

       
    }
}
