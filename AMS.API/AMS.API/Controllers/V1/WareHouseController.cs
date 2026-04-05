using AMS.API.Extensions;
using AMS.Model.Dto.Logistics;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Dto.Request;
using AMS.Model.Pagging;
using AMS.Model.Pagging.Logistics;
using AMS.Service.IRepository;
using AMS.Service.Repository;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{

    public class WareHouseController(IWareHouseService wareHouseService, ILogger<TypeController> logger) : BaseAPIV1Controller
    {
        private readonly IWareHouseService _wareHouseService = wareHouseService;
        private readonly ILogger<TypeController> _logger = logger;


        [HttpPost]
        public async Task<IActionResult> CreateAsync(WareHouseRequestDto @params)
        {
            return Ok(await _wareHouseService.ManageWarehouseAsync(@params));
        }


        [HttpGet]
        public async Task<IActionResult> GetAllWarehousesAsync()
        {
            return Ok(await _wareHouseService.GetAllWarehousesAsync());
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActiveWarehousesAsync()
        {
            return Ok(await _wareHouseService.GetActiveWarehousesAsync());
        }

        [HttpGet("active/region/{regionId}")]
        public async Task<IActionResult> GetActiveWarehousesByRegionIdAsync(int regionId)
        {
            return Ok(await _wareHouseService.GetActiveWarehousesByRegionIdAsync(regionId));
        }


        [HttpGet("paginated")]
        public async Task<IActionResult> RetrievePaginatedBrandsAsync([FromQuery] WarehouseParam @params)
        {
            var inventories = await _wareHouseService.RetrievePaginatedWarehouseAsync(@params, User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            Response.AddPaginationHeader(inventories.CurrentPage, inventories.PageSize, inventories.TotalCount, inventories.TotalPages);
            return Ok(inventories);
        }


        [HttpPatch("update-status")]
        public async Task<IActionResult> UpdateWarehouseStatusAsync([FromQuery] int id)
        {
            var result = await _wareHouseService.UpdateWarehouseStatusAsync(id);
            return Ok(result);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteWarehouseAsync([FromQuery] int id)
        {
            var result = await _wareHouseService.DeleteWarehouseAsync(id);
            return Ok(result);
        }

        [HttpGet("excel-export")]
        public async Task<IActionResult> ExcelExportAsync([FromQuery] WarehouseParam @params)
        {
            var fileContents = await _wareHouseService.ExcelExportAsync(@params);
            var fileName = $"AssetInventory_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        #region Warehouse Infrastructure



        [HttpPost("warehouse-infrastructure")]
        public async Task<IActionResult> ManageWarehouseInfrastructureAsync(WarehouseInfraRequestDto request)
        {
            return Ok(await _wareHouseService.ManageWarehouseInfrastructureAsync(request));
        }




        [HttpGet("paginated-infrastructure")]
        public async Task<IActionResult> RetrievePaginatedWarehouseInfrastructureAsync([FromQuery] WarehouseInfrastructureParam @params)
        {
            var inventories = await _wareHouseService.RetrievePaginatedWarehouseInfrastructureAsync(@params);
            Response.AddPaginationHeader(inventories.CurrentPage, inventories.PageSize, inventories.TotalCount, inventories.TotalPages);
            return Ok(inventories);
        }

        [HttpGet("warehouse/infrastructure/excel-export")]
        public async Task<IActionResult> WarehouseInfrastructureExcelExportAsync([FromQuery] WarehouseInfrastructureParam @params)
        {
            var fileContents = await _wareHouseService.WarehouseInfrastructureSummaryExcelExportAsync(@params);
            var fileName = $"WarehouseInfrastructure_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        #endregion

    }
}
