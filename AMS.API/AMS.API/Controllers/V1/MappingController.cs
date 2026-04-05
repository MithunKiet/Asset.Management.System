using AMS.Model.Dto.MappingDto;
using AMS.Model.Entities.Dto;
using AMS.Service.IRepository;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{
     
    public class MappingController(IMappingService mappingService) : BaseAPIV1Controller
    {
        private readonly IMappingService _mappingService = mappingService;
        [HttpPost("asset-brand")]
        public async Task<IActionResult> UpsertAssetBrandMappingAsync([FromBody]AssetBrandRequestDto assetBrandRequest)
        {
            return Ok(await _mappingService.UpsertAssetBrandMappingAsync(assetBrandRequest));
        }
    }
}
