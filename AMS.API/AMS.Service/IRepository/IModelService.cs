using AMS.Model.Dto;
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
    public interface IModelService
    {
        Task<Response<ModelMasterDto>> CreateModelAsync(ModelMasterDto model);
        Task<Response<List<ModelDto>>> GetModelAsync();

        Task<PagedList<ModelDto>> RetrievePaginatedModelsAsync(ModelParam modelParam);
        Task<Response<List<ModelDto>>> GetModelsByUserContextAsync();
        Task<Response<ModelDto>> UpdateModelStatusAsync(int id, int userId);
        Task<Response<ModelDto>> DeleteModelAsync(int id, int userId);
        Task<byte[]> ExcelExportAsync();
        Task<Response<List<ModelDto>>> GetModelsForBrandAndAssetAsync(int brandId, int assetId);
        Task<Response<List<ModelDto>>> GetAccessoryModelsByBrandAsync(int brandId);
        Task<Response<ModelMasterDto>> CreateAccessoryModelAsync(ModelMasterDto modelDto);
    }
}
