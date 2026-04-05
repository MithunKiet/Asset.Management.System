using AMS.Model.Dto.MappingDto;
using AMS.Model.Entities.Mapping;
using AMS.Model.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.Service.IRepository
{
    public interface IMappingService
    {
        Task<Response<AssetBrandMapping>> UpsertAssetBrandMappingAsync(AssetBrandRequestDto assetBrandRequest);
    }
}
