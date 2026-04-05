using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.Request;
using AMS.Model.Dto.ViewDto;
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
    public interface IVendorsService
    {
        Task<Response<VendorMasterReqDto>> CreateVendorAsync(VendorMasterReqDto vendor, string userId);
        Task<Response<List<VendorMasterDto>>> GetActiveVendorsAsync();
        Task<Response<VendorMasterDto>> UpdateVandorStatusAsync(int id, int userId);
        Task<Response<ModelDto>> DeleteVendorAsync(int id, int userId);
        Task<PagedList<VendorMasterDto>> RetrievePaginatedVendorsAsync(VendorMasterParam vendorParams, string userId);
        Task<Response<string>> UploadVendorDocsAsync(IFormFile file, int assetInvId, string rootPath, string baseUrl);
        Task<byte[]> ExcelExportAsync(VendorMasterParam vendorParams, string userId);
    }
}
