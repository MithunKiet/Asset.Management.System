using AMS.API.Extensions;
using AMS.Model.Dto.Request.AssetProcurement;
using AMS.Model.Pagging;
using AMS.Service.IRepository;
using AMS.Service.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AMS.API.Controllers.V1
{
    [Route("api/v{version:apiVersion}/asset-procurement")]
    public class AssetProcurementController(IAssetProcurementService assetProcurement) : BaseAPIV1Controller
    {

        [HttpPost]
        public async Task<IActionResult> SaveAssetProcurementAsync([FromBody] AssetProcurementRequestDto request)
            => Ok(await assetProcurement.SaveAssetProcurementAsync(request));

        [HttpGet]
        public async Task<IActionResult> GetPagedAssetProcurementAsync([FromQuery] AssetProcurementParam param)
        {
            var inventories = await assetProcurement.RetrievePaginatedAssetProcurementAsync(param);
            Response.AddPaginationHeader(inventories.CurrentPage, inventories.PageSize, inventories.TotalCount, inventories.TotalPages);
            return Ok(inventories);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
            => Ok(await assetProcurement.GetAssetProcurementByIdAsync(id));
        

        [HttpPost("close-financial-year/{financialYear}")]
        public async Task<IActionResult> CloseFinancialYear(string financialYear)
        {
            var result = await assetProcurement.CloseFinancialYearAsync(financialYear);
            return Ok(result);
        }

        [HttpGet("excel-export")]
        public async Task<IActionResult> ExcelExportAsync([FromQuery] AssetProcurementParam assetRequirementParam)
        {
            var fileContents = await assetProcurement.ExcelExportAsync(assetRequirementParam);
            var fileName = $"AssetRequirmentReport_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

    }
}
