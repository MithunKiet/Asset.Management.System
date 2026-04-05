using AMS.API.Extensions;
using AMS.Model.Dto.MasterDto;
using AMS.Model.Pagging;
using AMS.Service.IRepository;
using AMS.Service.Repository;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMS.API.Controllers.V1
{

    public class BrandController(IBrandService brand, ILogger<BrandController> logger) : BaseAPIV1Controller
    {
        private readonly IBrandService _brand = brand;
        private readonly ILogger<BrandController> _logger = logger;

        [HttpPost("create-update")]
        public async Task<IActionResult> CreateBranchAsync(BrandMasterDto brand)
        {
            return Ok(await _brand.CreateBrandAsync(brand, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
        }

        [HttpGet("brands")]
        public async Task<IActionResult> GetBranchAsync()
        {
            return Ok(await _brand.GetBrandsAsync());
        }

        [HttpGet("active-brands")]
        public async Task<IActionResult> GetActiveBrandsAsync()
        {
            return Ok(await _brand.GetActiveBrandsAsync());
        }
        [HttpGet("brands/by-asset")]
        public async Task<IActionResult> GetBrandsByAssetAsync([FromQuery] int assetId)
        {
            return Ok(await _brand.GetBrandsByAssetAsync(assetId));
        }

        [HttpGet("paginated")]
        public async Task<IActionResult> RetrievePaginatedBrandsAsync([FromQuery] BrandParams brandParams)
        {
            var brands = await _brand.RetrievePaginatedBrandsAsync(brandParams);
            Response.AddPaginationHeader(brands.CurrentPage, brands.PageSize, brands.TotalCount, brands.TotalPages);
            return Ok(brands);
        }

        [HttpGet("excel-export")]
        public async Task<IActionResult> ExcelExportAsync()
        {
            var fileContents = await _brand.ExcelExportAsync();
            var fileName = $"BrandMaster_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(fileContents, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpPatch("update-status")]
        public async Task<IActionResult> UpdateBranchStatusAsync([FromQuery] int id)
        {
            return Ok(await _brand.UpdateBrandStatusAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteBranchAsync([FromQuery] int id)
        {
            return Ok(await _brand.DeleteBrandAsync(id, Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value)));
        }

    }
}
