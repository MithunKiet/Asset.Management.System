using AMS.API.Extensions;
using AMS.Model.Dto;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Entities.Dto;
using AMS.Model.Pagging;
using AMS.Service.IRepository;
using AMS.Service.Repository;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{
    public class ModelController(IModelService model, ILogger<ModelController> logger) : BaseAPIV1Controller
    {
        private readonly IModelService _model = model;
        private readonly ILogger<ModelController> _logger = logger;

        [HttpPost("create-update")]
        public async Task<IActionResult> CreateModelAsync(ModelMasterDto model)
        {
            model.CreatedBy = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            return Ok(await _model.CreateModelAsync(model));
        }

        [HttpGet("models")]
        public async Task<IActionResult> GetModelAsync()
        {
            return Ok(await _model.GetModelAsync());
        }


        [HttpGet("brands/{brandId}/assets/{assetId}/models")]
        public async Task<IActionResult> GetModelsForBrandAndAssetAsync(int brandId, int assetId)
        {
            return Ok(await _model.GetModelsForBrandAndAssetAsync(brandId, assetId));
        }

        [HttpGet("paginated")]
        public async Task<IActionResult> RetrievePaginatedModelsAsync([FromQuery] ModelParam brandParams)
        {
            var brands = await _model.RetrievePaginatedModelsAsync(brandParams);
            Response.AddPaginationHeader(brands.CurrentPage, brands.PageSize, brands.TotalCount, brands.TotalPages);
            return Ok(brands);
        }

        [HttpGet("by-user-context")]
        public async Task<IActionResult> GetModelsByUserContextAsync()
        {
            return Ok(await _model.GetModelsByUserContextAsync());
        }

        [HttpPatch("update-status")]
        public async Task<IActionResult> UpdateModelStatusAsync([FromQuery] int id)
        {
            return Ok(await _model.UpdateModelStatusAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteBranchAsync([FromQuery] int id)
        {
            return Ok(await _model.DeleteModelAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpGet("excel-export")]
        public async Task<IActionResult> ExcelExportAsync()
        {
            var fileContents = await _model.ExcelExportAsync();
            var fileName = $"ModelMaster_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }


        [HttpGet("brands/{brandId}/accessory-models")]
        public async Task<IActionResult> GetAccessoryModelsByBrandAsync(int brandId)
        {
            return Ok(await _model.GetAccessoryModelsByBrandAsync(brandId));
        }

        [HttpPost("accessory/create")]
        public async Task<IActionResult> CreateAccessoryModelAsync([FromBody] ModelMasterDto modelDto)
        {
            return Ok(await _model.CreateAccessoryModelAsync(modelDto));
        }


    }
}
